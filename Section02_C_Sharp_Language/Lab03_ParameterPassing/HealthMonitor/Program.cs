namespace HealthMonitor
{
    internal class Program
    {
        // =========================================================================
        // SERVER HEALTH CONFIGURATION (Adjust here to simulate different rack loads)
        // =========================================================================
        private const int MaxSensorReadingId = 100;
        private const int OverheatThresholdCelsius = 80;
        private const int InitialUpsBatteryMah = 5000;
        // =========================================================================

        static void Main(string[] args)
        {
            Console.WriteLine("  LAB 03  SERVER HEALTH & PARAMETER PASSING");
            Console.WriteLine("  ────────────────────────────────────────────────────────────────");

            // 1. Pass by Value: Simulates CPU thermal offset without altering the live server baseline
            int baselineCpuTempCelsius = 25;
            Console.WriteLine("  PASS BY VALUE (ISOLATED COPY)");
            Console.WriteLine($"  {"CPU before",-18} {baselineCpuTempCelsius}°C");
            SimulateThermalOffsetByValue(baselineCpuTempCelsius);
            Console.WriteLine($"  {"CPU after",-18} {baselineCpuTempCelsius}°C");
            Console.WriteLine();

            // 2. 'in' Parameter: Read-only reference to enforce data-center rack voltage limits
            int maxRackVoltage = 240;
            Console.WriteLine("  READ-ONLY LIMIT");
            VerifyRackVoltageLimitReadOnly(in maxRackVoltage);
            Console.WriteLine();

            // 3. 'out' Parameters: Single-pass telemetry scan returning four metrics simultaneously
            // Inline 'out' variable declarations (C# 7.0+ standard syntax)
            ScanServerTelemetryStream(
                MaxSensorReadingId,
                OverheatThresholdCelsius,
                out int totalSamples,
                out int channelBSamples,
                out int overheatAlerts,
                out int cumulativeWattHours
            );

            Console.WriteLine("  MULTI-RETURN");
            Console.WriteLine($"  {"Telemetry window",-18} 1 → {MaxSensorReadingId}");
            Console.WriteLine($"  {"Samples processed",-18} {totalSamples}");
            Console.WriteLine($"  {"Channel-B samples",-18} {channelBSamples}");
            Console.WriteLine($"  {"Overheat alerts",-18} {$"{overheatAlerts}",-17} Threshold: {OverheatThresholdCelsius}°C");
            Console.WriteLine($"  {"Energy draw",-18} {cumulativeWattHours:N0} Wh");
            Console.WriteLine();

            // 4. 'ref' Parameter: Two-way reference to mutate the live UPS backup battery charge directly
            int upsBatteryMah = InitialUpsBatteryMah;
            int beforeBatteryMah = upsBatteryMah;
            int peakLoadDrawMah = 1250;
            DrainUpsBatteryByRef(ref upsBatteryMah, loadDrawMah: peakLoadDrawMah);

            Console.WriteLine("  TWO-WAY MUTATION");
            Console.WriteLine("  UPS backup battery");
            Console.WriteLine($"  {"Before peak load",-18} {beforeBatteryMah:N0} mAh");
            Console.WriteLine($"  {"After peak load",-18} {$"{upsBatteryMah:N0} mAh",-17} Used: {peakLoadDrawMah:N0} mAh");
        }

        // 1. Pass by Value Demonstration
        // - Domain meaning: Runs a sandbox CPU temperature calibration test on a copied value.
        // - Technical concept: Receives a copy of the argument's value. Modifying 'tempCelsius' locally
        //   has zero effect on 'baselineCpuTempCelsius' in the caller scope.
        static void SimulateThermalOffsetByValue(int tempCelsius)
        {
            tempCelsius += 15;
            Console.WriteLine($"  {"Calibration copy",-18} {tempCelsius}°C  (Local copy only)");
        }

        // 2. 'in' Parameter Demonstration
        // - Domain meaning: Reads the server rack's hardware voltage ceiling without risking accidental mutation.
        // - Technical concept: Passes the variable by reference while enforcing compile-time
        //   immutability. Attempting 'voltageLimit = 220' triggers a compiler error.
        static void VerifyRackVoltageLimitReadOnly(in int voltageLimit)
        {
            // voltageLimit = 220; // Compile-time error: Cannot assign to variable 'voltageLimit' because it is a readonly variable
            Console.WriteLine($"  {"Rack ceiling",-18} {voltageLimit} V");
        }

        // 3. 'out' Parameters Demonstration (Solving the multi-return single-pass problem)
        // - Domain meaning: Scans sequential server sensor readings (1..maxReadingId) in a single loop pass
        //   to aggregate sample counts, channel distribution, thermal alerts, and total energy draw.
        // - Technical concept: 'out' parameters act as output channels. The method is strictly
        //   required to assign a value to every 'out' parameter before returning.
        static void ScanServerTelemetryStream(
            int maxReadingId,
            int overheatThreshold,
            out int sampleCount,
            out int evenChannelCount,
            out int alertCount,
            out int totalEnergyWh)
        {
            // Mandatory initialization of all 'out' parameters inside the method body
            sampleCount = 0;
            evenChannelCount = 0;
            alertCount = 0;
            totalEnergyWh = 0;

            for (int reading = 1; reading <= maxReadingId; reading++)
            {
                sampleCount++;
                totalEnergyWh += reading;

                if (reading % 2 == 0)
                {
                    evenChannelCount++;
                }

                if (reading >= overheatThreshold)
                {
                    alertCount++;
                }
            }
        }

        // 4. 'ref' Parameter Demonstration
        // - Domain meaning: Deducts peak server rack load draw directly from the live UPS backup battery reserve.
        // - Technical concept: 'ref' grants read-write access to the caller's original memory slot.
        //   Unlike 'out', the variable must be initialized before being passed, and the method is not
        //   forced to overwrite it on every code path.
        static void DrainUpsBatteryByRef(ref int remainingMah, int loadDrawMah)
        {
            if (loadDrawMah > 0 && remainingMah >= loadDrawMah)
            {
                remainingMah -= loadDrawMah;
            }
        }
    }
}
