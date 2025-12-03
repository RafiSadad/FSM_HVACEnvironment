// File: tb_hvac_fsm.v
// Testbench untuk sistem HVAC
`timescale 1ns/1ps [cite: 508]

module tb_hvac_fsm;

    // Inputs
    reg clk;
    reg reset_n;
    reg S1, S2, S3, S4, S5, S6;

    // Outputs
    wire A1, A2, A3, A4, A5, A6;
    wire [1:0] state_out;

    // Instantiate Unit Under Test (UUT) [cite: 514]
    hvac_fsm uut (
        .clk(clk), 
        .reset_n(reset_n), 
        .S1(S1), .S2(S2), .S3(S3), .S4(S4), .S5(S5), .S6(S6), 
        .A1(A1), .A2(A2), .A3(A3), .A4(A4), .A5(A5), .A6(A6),
        .state_out(state_out)
    );

    // Clock Generation (Periode 10ns) [cite: 520]
    initial begin
        clk = 0;
        forever #5 clk = ~clk;
    end

    // Test Sequence
    initial begin
        // Setup file dump untuk GTKWave [cite: 834]
        $dumpfile("hvac_waveform.vcd");
        $dumpvars(0, tb_hvac_fsm);

        // --- SKENARIO 1: Inisialisasi ---
        reset_n = 0; S1=0; S2=0; S3=0; S4=0; S5=0; S6=0;
        #20 reset_n = 1;
        $display("Time=%0t | Reset Lifted, State should be NORMAL (00)", $time);

        // --- SKENARIO 2: Cooling Risk (Suhu Tinggi) ---
        // Referensi Tabel Kebenaran Baris 32 
        #40 S1 = 1; 
        $display("Time=%0t | Input S1=1. Expect State COOLING (01). A1-A4 ON", $time);

        // --- SKENARIO 3: Eskalasi ke Auxiliary (Suhu + Lembab) ---
        // Referensi Tabel Kebenaran Baris 48 
        #40 S2 = 1; 
        $display("Time=%0t | Input S1=1, S2=1. Expect State AUX (10). A1-A5 ON", $time);

        // --- SKENARIO 4: EMERGENCY (Asap Terdeteksi) ---
        // Referensi Tabel Kebenaran Baris 50 
        #40 S5 = 1; 
        $display("Time=%0t | Input S5=1. Expect State EMERGENCY (11). ALL ON", $time);

        // --- SKENARIO 5: Power Failure saat Emergency ---
        // Referensi Tabel Kebenaran Baris 51 
        #40 S6 = 1;
        $display("Time=%0t | Input S6=1. Expect Stay EMERGENCY", $time);

        // --- SKENARIO 6: Sensor Normal, Reset System ---
        #40 S1=0; S2=0; S5=0; S6=0; 
        $display("Time=%0t | All Sensors 0. Expect State NORMAL (00)", $time);

        #40 $finish;
    end
    
endmodule