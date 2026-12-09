namespace SmartGridTelemetryPasser
{
    internal class Program
    {
        // =========================================================================
        // TELEMETRY CONFIGURATION (Adjust here to simulate different sensor windows)
        // =========================================================================
        private const int MaxSensorReadingId = 100;
        private const int OverheatThresholdCelsius = 80;
        private const int InitialBatteryReserveMah = 5000;
        // =========================================================================

        static void Main(string[] args)
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine(" LAB 03: SMART GRID TELEMETRY & PARAMETER PASSING");
            Console.WriteLine("=================================================================\n");

            // 1. Pass by Value: Simulates calibration offset without altering the live sensor baseline
            int baselineTempCelsius = 25;
            Console.WriteLine($"[1. Pass by Value] Live Sensor Baseline Before: {baselineTempCelsius}C");
            SimulateCalibrationOffsetByValue(baselineTempCelsius);
            Console.WriteLine($"[1. Pass by Value] Live Sensor Baseline After : {baselineTempCelsius}C (Unchanged)\n");

            // 2. 'in' Parameter: Read-only reference to enforce hardware safety limits
            int maxGridVoltage = 240;
            VerifyGridVoltageLimitReadOnly(in maxGridVoltage);
            Console.WriteLine();

            // 3. 'out' Parameters: Single-pass telemetry scan returning four metrics simultaneously
            // Inline 'out' variable declarations (C# 7.0+ standard syntax)
            ScanTelemetryStream(
                MaxSensorReadingId,
                OverheatThresholdCelsius,
                out int totalSamples,
                out int channelBSamples,
                out int overheatAlerts,
                out int cumulativeWattHours
            );

            Console.WriteLine($"[3. 'out' Multi-Return] Telemetry Window 1..{MaxSensorReadingId}:");
            Console.WriteLine($"   - Total Samples Processed : {totalSamples}");
            Console.WriteLine($"   - Channel-B (Even) Samples: {channelBSamples}");
            Console.WriteLine($"   - Overheat Alerts (>={OverheatThresholdCelsius}C) : {overheatAlerts}");
            Console.WriteLine($"   - Cumulative Energy Draw  : {cumulativeWattHours} Wh\n");

            // 4. 'ref' Parameter: Two-way reference to mutate the live backup battery charge directly
            int backupBatteryMah = InitialBatteryReserveMah;
            Console.WriteLine($"[4. 'ref' Two-Way] Backup Battery Before Peak Load: {backupBatteryMah} mAh");
            DrainBackupBatteryByRef(ref backupBatteryMah, loadDrawMah: 1250);
            Console.WriteLine($"[4. 'ref' Two-Way] Backup Battery After Peak Load : {backupBatteryMah} mAh (Mutated directly)");
        }

        // 1. Pass by Value Demonstration
        // - Domain meaning: Runs a sandbox temperature calibration test on a copied value.
        // - Technical concept: Receives a copy of the argument's value. Modifying 'tempCelsius' locally
        //   has zero effect on 'baselineTempCelsius' in the caller scope.
        static void SimulateCalibrationOffsetByValue(int tempCelsius)
        {
            tempCelsius += 15;
            Console.WriteLine($"   -> Inside calibration sandbox (local copy): {tempCelsius}C");
        }

        // 2. 'in' Parameter Demonstration
        // - Domain meaning: Reads the substation's hardware voltage ceiling without risking accidental mutation.
        // - Technical concept: Passes the variable by reference while enforcing compile-time
        //   immutability. Attempting 'voltageLimit = 220' triggers a compiler error.
        static void VerifyGridVoltageLimitReadOnly(in int voltageLimit)
        {
            // voltageLimit = 220; // Compile-time error: Cannot assign to variable 'voltageLimit' because it is a readonly variable
            Console.WriteLine($"[2. 'in' Read-Only] Enforcing immutable substation ceiling: {voltageLimit}V");
        }

        // 3. 'out' Parameters Demonstration (Solving the multi-return single-pass problem)
        // - Domain meaning: Scans sequential sensor readings (1..maxReadingId) in a single loop pass
        //   to aggregate sample counts, channel distribution, thermal alerts, and total energy draw.
        // - Technical concept: 'out' parameters act as output channels. The method is strictly
        //   required to assign a value to every 'out' parameter before returning.
        static void ScanTelemetryStream(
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
        // - Domain meaning: Deducts peak grid load draw directly from the live backup battery reserve.
        // - Technical concept: 'ref' grants read-write access to the caller's original memory slot.
        //   Unlike 'out', the variable must be initialized before being passed, and the method is not
        //   forced to overwrite it on every code path.
        static void DrainBackupBatteryByRef(ref int remainingMah, int loadDrawMah)
        {
            if (loadDrawMah > 0 && remainingMah >= loadDrawMah)
            {
                remainingMah -= loadDrawMah;
            }
        }
    }
}