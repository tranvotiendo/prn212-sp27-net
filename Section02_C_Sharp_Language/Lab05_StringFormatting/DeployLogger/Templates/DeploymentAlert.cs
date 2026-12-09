namespace DeployLogger.Templates
{
    internal class DeploymentAlert
    {
        public static void PrintDeployBanner()
        {
            Console.WriteLine(
@"  ========================================
  [NEXUSCLOUD DEPLOYMENT STATUS: SUCCESS]
  Environment : Production-VN
  Server Node : HCMC-Cluster-01
  Check logs  : Ready for traffic
  ========================================");
        }
    }
}
