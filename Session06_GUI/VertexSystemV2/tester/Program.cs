using Microsoft.EntityFrameworkCore;
using Repositories;
using Repositories.Entities;

namespace Tester
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ItassetManagementContext context = new ItassetManagementContext();

            List<Asset> assets = context.Assets.ToList();

            Console.WriteLine($"Total Assets: {assets.Count}");
            Console.WriteLine("--------------------------------------------------------------------------------------------------------");
            Console.WriteLine($"{"ID",-4} | {"Code",-10} | {"Device Name",-20} | {"IP Address",-16} | {"Type",-15} | {"Location"}");
            Console.WriteLine("--------------------------------------------------------------------------------------------------------");

            assets.ForEach(a =>
            {
                string ip = string.IsNullOrWhiteSpace(a.IpAddress) ? "N/A" : a.IpAddress;
                string typeName = a.DeviceType?.Name ?? a.DeviceTypeId.ToString();
                Console.WriteLine($"{a.Id,-4} | {a.AssetCode,-10} | {a.DeviceName,-20} | {ip,-16} | {typeName,-15} | {a.Location}");
            });

            Console.WriteLine("--------------------------------------------------------------------------------------------------------");
        }
    }
}