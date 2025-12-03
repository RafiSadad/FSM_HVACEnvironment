// File: hvac_fsm.v
// Deskripsi: FSM Kontroler HVAC Ruang Server GPU (4 State)
// Author: Rafi Sadad Ar-Rabbani (2042241105)

module hvac_fsm (
    input  wire clk,
    input  wire reset_n,       // Active-low reset
    input  wire S1,            // Temp Sensor (>25 C) [cite: 33]
    input  wire S2,            // Humidity Sensor (<40% or >60%) [cite: 48]
    input  wire S3,            // Diff Pressure (<3 Pa or >15 Pa) [cite: 66]
    input  wire S4,            // Airflow Velocity (<0.5 m/s) [cite: 80]
    input  wire S5,            // Smoke Detector (>0.5%) [cite: 95]
    input  wire S6,            // Power/PUE Meter (Power Failure) [cite: 110]
    output reg  A1,            // VFD Fan [cite: 126]
    output reg  A2,            // Damper [cite: 126]
    output reg  A3,            // Chiller Comp [cite: 126]
    output reg  A4,            // Valve Control [cite: 126]
    output reg  A5,            // Humidifier [cite: 126]
    output reg  A6,            // ATS Switch [cite: 126]
    output reg [1:0] state_out // Untuk monitoring di GTKWave
);

    // State Encoding (2 Qubits representation) [cite: 160]
    localparam [1:0]
        X_NORMAL    = 2'b00,
        X_COOLING   = 2'b01,
        X_AUX       = 2'b10,
        X_EMERGENCY = 2'b11;

    reg [1:0] state, next_state;

    // --- CONDITION FLAGS (Definisi Sinyal Kondisi) [cite: 311-320] ---
    wire EMER_REQ; 
    wire AUX_REQ;
    wire COOL_REQ;
    wire RESET_REQ;

    // Logika Priority Flags
    // Emergency: Asap (S5), Power Fail (S6), atau >= 4 sensor aktif (opsional) [cite: 312]
    assign EMER_REQ  = (S5 || S6); 
    
    // Auxiliary: S1 (Temp) DAN S2 (Humid) aktif bersamaan, tanpa Emergency [cite: 316]
    assign AUX_REQ   = (S1 && S2) && !EMER_REQ;

    // Cooling: Salah satu dari Temp(S1), Press(S3), atau Air(S4) aktif [cite: 314]
    assign COOL_REQ  = (S1 || S3 || S4) && !EMER_REQ && !AUX_REQ;

    // Reset: Semua sensor aman (0) [cite: 318]
    assign RESET_REQ = (!S1 && !S2 && !S3 && !S4 && !S5 && !S6);

    // --- STATE REGISTER (Sequential Logic) [cite: 422] ---
    always @(posedge clk or negedge reset_n) begin
        if (!reset_n)
            state <= X_NORMAL;
        else
            state <= next_state;
    end

    // Assign state ke output untuk debugging
    always @(*) state_out = state;

    // --- NEXT STATE LOGIC (Combinational Logic) [cite: 429] ---
    always @(*) begin
        next_state = state; // Default stay
        
        // Priority 1: Emergency [cite: 337]
        if (EMER_REQ) begin
            next_state = X_EMERGENCY;
        end 
        // Priority 2: Reset to Normal [cite: 338]
        else if (RESET_REQ) begin
            next_state = X_NORMAL;
        end 
        // Priority 3: State Transitions
        else begin
            case (state)
                X_NORMAL: begin
                    if (AUX_REQ) next_state = X_AUX;
                    else if (COOL_REQ) next_state = X_COOLING; // [cite: 218]
                end

                X_COOLING: begin
                    if (AUX_REQ) next_state = X_AUX; // Eskalasi ke Aux [cite: 216]
                    else if (!COOL_REQ && !AUX_REQ) next_state = X_NORMAL;
                end

                X_AUX: begin
                    if (!AUX_REQ && COOL_REQ) next_state = X_COOLING; // De-eskalasi
                    else if (!AUX_REQ && !COOL_REQ) next_state = X_NORMAL;
                end

                X_EMERGENCY: begin
                    // Tetap di EMERGENCY sampai RESET_REQ terpenuhi (logic di atas) [cite: 221]
                    next_state = X_EMERGENCY;
                end
            endcase
        end
    end

    // --- OUTPUT LOGIC (Moore Machine) [cite: 356, 464] ---
    always @(*) begin
        // Default semua OFF
        {A1, A2, A3, A4, A5, A6} = 6'b000000;

        case (state)
            X_NORMAL: begin
                // Semua OFF [cite: 358]
            end
            X_COOLING: begin
                // Fan, Damper, Chiller, Valve ON [cite: 359]
                {A1, A2, A3, A4} = 4'b1111; 
            end
            X_AUX: begin
                // All HVAC ON (termasuk Humidifier) [cite: 360]
                {A1, A2, A3, A4, A5} = 5'b11111;
            end
            X_EMERGENCY: begin
                // All Systems + ATS ON [cite: 361]
                {A1, A2, A3, A4, A5, A6} = 6'b111111;
            end
        endcase
    end
endmodule