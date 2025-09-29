using System;
using Nethereum.Web3;

class DefiCSharp
{
    static async System.Threading.Tasks.Task Main(string[] args)
    {
        var web3 = new Web3("https://mainnet.infura.io/v3/YOUR-INFURA-PROJECT-ID");
        var clientVersion = await web3.ClientVersion.SendRequestAsync();
        Console.WriteLine("Connected to Ethereum network");
        Console.WriteLine("Client version: " + clientVersion);
    }
}
