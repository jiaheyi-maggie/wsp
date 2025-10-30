namespace WSP;

/// <summary>
/// 
/// Stack Manipulation (IMP: [Space])
/// Command			    Parameters	        Meaning 
/// [Space]				Number			        Push the number onto the stack
/// [Tab][Space]        Number                  Copy the nth item on the stack (given by the argument) onto the top of the stack
/// [Tab][LF]           Number                  Slide n items off the stack, keeping the top item
/// [LF][Space]			-					    Duplicate the top item on the stack 
/// [LF][Tab]			-					    Swap the top two items on the stack 
/// [LF][LF]			-					    Discard the top item on the stack 
/// 
/// Arithmetic (IMP: [Tab][Space])
/// Command				Parameters	        Meaning 
/// [Space][Space]	    -						Addition 
/// [Space][Tab]		-						Subtraction 
/// [Space][LF]			-						Multiplication 
/// [Tab][Space]		-						Integer Division 
/// [Tab][Tab]			-						Modulo
/// 
/// Heap Access (IMP: [Tab][Tab])
/// Command				Parameters	        Meaning 
/// [Space]				-				        Store 
/// [Tab]				-				        Retrieve
/// 
/// Flow Control (IMP: [LF])
/// Command				Parameters	        Meaning 
/// [Space][Space]	    Label				    Mark a location in the program 
/// [Space][Tab]		Label				    Call a subroutine 
/// [Space][LF]			Label				      unconditionally to a label 
/// [Tab][Space]		Label				    Jump to a label if the top of the stack is zero 
/// [Tab][Tab]			Label				    Jump to a label if the top of the stack is negative 
/// [Tab][LF]				-				    End a subroutine and transfer control back to the caller 
/// [LF][LF]				-					End the program
/// 
/// I/O (IMP: [Tab][LF])
/// Command				Parameters	        Meaning 
/// [Space][Space]	    -						Output the character at the top of the stack 
/// [Space][Tab]		-						Output the number at the top of the stack 
/// [Tab][Space]		-						Read a character and place it in the location given by the top of the stack 
/// [Tab][Tab]			-						Read a number and place it in the location given by the top of the stack 
/// 
/// </summary>
public enum CommandType
{
    // Stack (IMP: [Space])
    push, // SS: Push number onto stack
    dup, // SLS: Duplicate the top item on the stack
    cpy, // STS: Copy the nth item on the stack (given by the argument) onto the top of the stack
    slide, // STL: Slide n items off the stack, keeping the top item
    swap, // SLT: Swap the top two items on the stack
    pop, // SLL: Discard the top item on the stack

    // Arithmetic (IMP: [Tab][Space])
    add, // TSSS: Addition
    sub, // TSST: Subtraction
    mul, // TSSL: Multiplication
    div, // TSTS: Integer Division
    mod, // TSTT: Modulo

    // Heap Access (IMP: [Tab][Tab])
    put, // TTS: Store
    load, // TTT: Retrieve

    // Flow Control (IMP: [LF])
    mark, // LSS: Mark a location in the program
    call, // LST: Call a subroutine
    jmp, // LSL: Jump unconditionally to a label
    jmpz, // LTS: Jump to a label if the top of the stack is zero
    jmpn, // LTT: Jump to a label if the top of the stack is negative
    ret, // LTL: End a subroutine and transfer control back to the caller
    end, // LLL: End the program

    // I/O (IMP: [Tab][LF])
    wrc, // TLSS: Output the character at the top of the stack
    wrn, // TLST: Output the number at the top of the stack
    rdc, // TLTS: Read a character and place it in the location given by the top of the stack
    rdn // TLTT: Read a number and place it in the location given by the top of the stack
}

public class WhitespaceCommand {
    public CommandType Command { get; }
    public int? NumParam { get; set; } 
    public string? StrParam { get; set; }


    public WhitespaceCommand(CommandType command) {
        Command = command;
    }
    public WhitespaceCommand(CommandType command, int? numParam) {
        Command = command;
        NumParam = numParam;

    }
    public WhitespaceCommand(CommandType command, string? strParam)
    {
        Command = command;
        StrParam = strParam;
    }

    public override string ToString()
    {
        if (NumParam.HasValue()) {
            return $"{Command}({NumParam})";
        } else if (StrParam.HasValue()) {
            return $"{Command}({StrParam})";
        }
        return Command.ToString();
    }
    
}