using System;
using System.Threading;
using System.Collections.Generic;

namespace EnvironmentalControlSystem
{
    // Definisi 4 State Utama FSM
    public enum HvacState
    {
        Normal,     // 00: Semua aman
        Cooling,    // 01: Risiko Termal/Airflow
        Auxiliary,  // 10: Risiko Lingkungan + Termal
        Emergency   // 11: Asap atau Power Failure
    }

    public class HvacController
    {
        // Properti State saat ini
        public HvacState CurrentState { get; private set; } = HvacState.Normal;

        // Output Aktuator (A1 - A6)
        public bool A1_FanMotor { get; private set; }
        public bool A2_Damper { get; private set; }
        public bool A3_Chiller { get; private set; }
        public bool A4_Valve { get; private set; }
        public bool A5_Humidifier { get; private set; }
        public bool A6_ATS { get; private set; }

        /// <summary>
        /// Fungsi utama untuk memperbarui logika sistem (Step)
        /// </summary>
        public void Step(bool S1, bool S2, bool S3, bool S4, bool S5, bool S6)
        {
            // ---------------------------------------------------------
            // 1. CONDITION FLAGS (LOGIKA KOMBINASIONAL)
            // ---------------------------------------------------------

            // EMER_REQ: Prioritas Tertinggi (Smoke atau Power Fail)
            // S5 = Smoke, S6 = Power Failure
            bool emerReq = (S5 || S6);

            // AUX_REQ: Kombinasi Temp (S1) DAN Humidity (S2)
            bool auxReq = !emerReq && S1 && S2;

            // COOL_REQ: Salah satu dari Temp (S1), Pressure (S3), atau Airflow (S4) bermasalah
            bool coolReq = !emerReq && !auxReq && (S1 || S3 || S4);

            // RESET_REQ: Semua sensor kembali normal (False/0)
            bool resetReq = !S1 && !S2 && !S3 && !S4 && !S5 && !S6;

            // ---------------------------------------------------------
            // 2. NEXT STATE LOGIC (TRANSISI STATE)
            // ---------------------------------------------------------
            HvacState nextState = CurrentState;

            if (emerReq)
            {
                // Kondisi Darurat langsung override semua state
                nextState = HvacState.Emergency;
            }
            else if (resetReq)
            {
                // Jika semua aman, kembali ke Normal
                nextState = HvacState.Normal;
            }
            else
            {
                // Logika perpindahan bertahap
                switch (CurrentState)
                {
                    case HvacState.Normal:
                        if (auxReq) nextState = HvacState.Auxiliary;
                        else if (coolReq) nextState = HvacState.Cooling;
                        break;

                    case HvacState.Cooling:
                        if (auxReq) nextState = HvacState.Auxiliary; // Eskalasi
                        else if (!coolReq && !auxReq) nextState = HvacState.Normal; // De-eskalasi
                        break;

                    case HvacState.Auxiliary:
                        if (!auxReq && coolReq) nextState = HvacState.Cooling; // Turun ke Cooling
                        else if (!auxReq && !coolReq) nextState = HvacState.Normal; // Turun ke Normal
                        break;

                    case HvacState.Emergency:
                        // Tetap di Emergency sampai resetReq terpenuhi
                        break;
                }
            }

            // Update State
            CurrentState = nextState;

            // ---------------------------------------------------------
            // 3. OUTPUT LOGIC (MOORE MACHINE)
            // ---------------------------------------------------------
            UpdateOutputs();
        }

        private void UpdateOutputs()
        {
            // Reset dulu semua ke False
            A1_FanMotor = A2_Damper = A3_Chiller = A4_Valve = A5_Humidifier = A6_ATS = false;

            switch (CurrentState)
            {
                case HvacState.Normal:
                    // Semua OFF (000000)
                    break;

                case HvacState.Cooling:
                    // Cooling System Active (A1-A4 ON)
                    A1_FanMotor = true;
                    A2_Damper = true;
                    A3_Chiller = true;
                    A4_Valve = true;
                    break;

                case HvacState.Auxiliary:
                    // All HVAC Active (A1-A5 ON)
                    A1_FanMotor = true;
                    A2_Damper = true;
                    A3_Chiller = true;
                    A4_Valve = true;
                    A5_Humidifier = true;
                    break;

                case HvacState.Emergency:
                    // Critical + ATS (A1-A6 ON)
                    A1_FanMotor = true;
                    A2_Damper = true;
                    A3_Chiller = true;
                    A4_Valve = true;
                    A5_Humidifier = true;
                    A6_ATS = true;
                    break;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            HvacController system = new HvacController();

            Console.WriteLine("=============================================================");
            Console.WriteLine("   SIMULASI SISTEM KONTROL HVAC RUANG SERVER (C# ONLY)   ");
            Console.WriteLine("=============================================================\n");

            // Definisi Skenario Pengujian
            // Format: (Nama, S1, S2, S3, S4, S5, S6)
            var scenarios = new List<(string Name, bool s1, bool s2, bool s3, bool s4, bool s5, bool s6)>
            {
                ("1. KONDISI NORMAL (Start)", false, false, false, false, false, false),
                ("2. RISIKO TERMAL (Suhu Naik > 25 C)", true, false, false, false, false, false),
                ("3. RISIKO GANDA (Suhu + Humidity)", true, true, false, false, false, false),
                ("4. KEBAKARAN (Smoke Detected!)", true, true, false, false, true, false),
                ("5. RISIKO HILANG (Sensor Kembali Normal)", false, false, false, false, false, false),
                ("6. KEGAGALAN DAYA (Power Failure)", false, false, false, false, false, true)
            };

            foreach (var test in scenarios)
            {
                Console.WriteLine($"--- SCENARIO: {test.Name} ---");
                Console.WriteLine($"INPUT SENSOR: S1={B(test.s1)} S2={B(test.s2)} S3={B(test.s3)} S4={B(test.s4)} S5={B(test.s5)} S6={B(test.s6)}");

                // Jalankan logika FSM
                system.Step(test.s1, test.s2, test.s3, test.s4, test.s5, test.s6);

                // Tampilkan Output State & Aktuator
                PrintStatus(system);

                Console.WriteLine(); // Spasi antar skenario
                Thread.Sleep(1500);  // Delay agar mudah dibaca sesuai PDF
            }

            Console.WriteLine("\nSimulasi Selesai. Tekan tombol apa saja untuk keluar...");
            Console.ReadKey();
        }

        // Helper untuk memformat output boolean (1/0)
        static string B(bool val) => val ? "1" : "0";
        static string OnOff(bool val) => val ? "[ON]" : "[OFF]";

        static void PrintStatus(HvacController sys)
        {
            // Pewarnaan Output Console
            Console.Write("STATE SAAT INI: ");
            if (sys.CurrentState == HvacState.Normal) Console.ForegroundColor = ConsoleColor.Green;
            else if (sys.CurrentState == HvacState.Emergency) Console.ForegroundColor = ConsoleColor.Red;
            else Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine(sys.CurrentState.ToString().ToUpper());
            Console.ResetColor();

            Console.WriteLine("STATUS AKTUATOR:");
            Console.WriteLine($"  A1 (Fan Motor)  : {OnOff(sys.A1_FanMotor)}");
            Console.WriteLine($"  A2 (Damper)     : {OnOff(sys.A2_Damper)}");
            Console.WriteLine($"  A3 (Chiller)    : {OnOff(sys.A3_Chiller)}");
            Console.WriteLine($"  A4 (Valve)      : {OnOff(sys.A4_Valve)}");
            Console.WriteLine($"  A5 (Humidifier) : {OnOff(sys.A5_Humidifier)}");
            Console.WriteLine($"  A6 (ATS Switch) : {OnOff(sys.A6_ATS)}");
        }
    }
}