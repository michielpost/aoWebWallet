using aoWebWallet.Models;
using aoWebWallet.Extensions;
using ArweaveBlazor;
using ArweaveBlazor.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using webvNext.DataLoader;

namespace aoWebWallet.Services
{
    public class CreateTokenService(ArweaveService arweaveService, TransactionService transactionService) : ObservableObject
    {
        public DataLoaderViewModel<string> CreateTokenProgress { get; set; } = new();

        public void Reset()
        {
            CreateTokenProgress = new();
        }

        public string GetTokenProcessCode(string address, CreateTokenModel tokenModel)
        {
            string data = EmbeddedResourceReader.ReadResource("aoWebWallet.ProcessTemplates.token.lua");

            // Values are user supplied, so they are escaped before being placed inside the
            // single quoted Lua strings of the template to prevent code injection.
            data = data.Replace("ao.id", LuaHelper.ToLuaStringLiteral(address));
            data = data.Replace("$Denomination$", tokenModel.Denomination.ToString());
            data = data.Replace("$Name$", LuaHelper.EscapeString(tokenModel.Name));
            data = data.Replace("$Ticker$", LuaHelper.EscapeString(tokenModel.Ticker));
            data = data.Replace("$Logo$", LuaHelper.EscapeString(tokenModel.LogoUrl));

            return data;
        }

        public Task<string?> CreateToken(Wallet wallet, CreateTokenModel tokenModel, string data)
            => CreateTokenProgress.DataLoader.LoadAsync(async () =>
            {

                var address = wallet.Address;
                string? jwk = wallet.GetJwkSecret();
                if (wallet.NeedsUnlock)
                    throw new Exception("Wallet is locked");

                string newProcessId = await CreateEmptyProcess(tokenModel.Name, jwk);

                if (string.IsNullOrWhiteSpace(newProcessId))
                {
                    CreateTokenProgress.DataLoader.ProgressMsg = "Failed to create new process";
                    return null;
                }
                else
                {
                    Console.WriteLine("processId: " + newProcessId);
                }

                string? dataId = null;
                int attempts = 0;
                const int maxRetries = 10;
                const int retryDelay = 2000; // 2 seconds

                CreateTokenProgress.DataLoader.ProgressMsg = "Submitting token data...";
                CreateTokenProgress.ForcePropertyChanged();

                while (dataId == null && attempts < maxRetries)
                {
                    // Count every attempt, also the ones that return no id without throwing,
                    // otherwise the loop would never end.
                    attempts++;

                    try
                    {
                        await Task.Delay(retryDelay);
                        dataId = await arweaveService.SendAsync(jwk, newProcessId, address, data, new List<Tag>
                    {
                        new Tag() { Name = "Action", Value = "Eval"},
                    });
                        Console.WriteLine($"Attempt {attempts}, dataId: {dataId}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Attempt {attempts} failed: {ex.Message}");
                    }
                }

                if (dataId == null)
                {
                    CreateTokenProgress.DataLoader.ProgressMsg = $"Failed to reach process after maximum retries ({maxRetries})";
                    return null;
                }

                if (dataId != null)
                {
                    CreateTokenProgress.DataLoader.ProgressMsg = "Minting new tokens...";
                    CreateTokenProgress.ForcePropertyChanged();

                    var mintResult = await arweaveService.SendAsync(jwk, newProcessId, null, null, new List<ArweaveBlazor.Models.Tag>
                    {
                        new ArweaveBlazor.Models.Tag { Name = "Target", Value = newProcessId},
                        new ArweaveBlazor.Models.Tag { Name = "Action", Value = "Mint"},
                        new ArweaveBlazor.Models.Tag { Name = "Quantity", Value = tokenModel.MintQuantityForTag}
                    });
                    Console.WriteLine("mintResult: " + mintResult);

                }

                CreateTokenProgress.DataLoader.ProgressMsg = "Token created successfully!";
                return newProcessId;
            }, x => CreateTokenProgress.Data = x);

        private async Task<string> CreateEmptyProcess(string? processName, string? jwk)
        {
            string moduleId = "bkjb55i07GUCUSWROtKK4HU1mBS_X0TyH3M5jMV6aPg";
            string schedulerId = "_GQ33BkPtZrqxA84vM8Zk-N2aO0toNNu_C-l-rawrBA";

            CreateTokenProgress.DataLoader.ProgressMsg = "Deploying new process...";
            CreateTokenProgress.ForcePropertyChanged();

            string newProcessId = await arweaveService.CreateProcess(jwk, moduleId, new List<Tag> {
                    new Tag { Name = "App-Name", Value  = "aoww" },
                    new Tag() { Name = "Name", Value = processName ?? string.Empty},

                }, scheduler: schedulerId);

            Console.WriteLine($"Finished creating process: {newProcessId}");
            return newProcessId;
        }
    }
}