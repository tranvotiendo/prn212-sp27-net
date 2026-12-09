namespace ClusterRegistry
{
    /// <summary>
    /// Represents a NexusCloud server node record in the cluster registry.
    /// </summary>
    public class ServerNode
    {
        private string _nodeId;
        private string _clusterName;
        private int _provisionYear;

        // Kept public temporarily in Lab 06 to demonstrate shared Heap mutation across reference aliases.
        public double UptimeScore;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServerNode"/> class.
        /// </summary>
        public ServerNode(string nodeId, string clusterName, int provisionYear, double uptimeScore)
        {
            _nodeId = nodeId;
            _clusterName = clusterName;
            _provisionYear = provisionYear;
            UptimeScore = uptimeScore;
        }

        /// <summary>
        /// Prints the formatted server node record to the console.
        /// </summary>
        public void ShowNodeInfo(string label = "Node record")
        {
            Console.WriteLine(
                $"  {label,-18} ID: {_nodeId,-8} | Cluster: {_clusterName,-16} | Year: {_provisionYear} | Uptime: {UptimeScore,5:F2}%");
        }
    }
}
