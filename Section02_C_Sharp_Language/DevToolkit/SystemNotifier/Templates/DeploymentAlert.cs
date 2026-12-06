using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemNotifier.Templates
{
    internal class DeploymentAlert
    {
        public static void PrintDeployBanner()
        {
Console.WriteLine(
@"========================================
[SYSTEM DEPLOYMENT STATUS: SUCCESS]
Environment : Production-VN
Server Node : HCMC-Cluster-01
Check logs  : Ready for traffic
========================================");
        }
    }
}
