using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace WSP;

	/// <summary>
	/// Stack Manipulation (IMP: [Space])
	/// Command					Parameters	Meaning 
	/// [Space]					Number			Push the number onto the stack 
	/// [LF][Space]			-						Duplicate the top item on the stack 
	/// [LF][Tab]				-						Swap the top two items on the stack 
	/// [LF][LF]				-						Discard the top item on the stack 
	/// 
	/// Arithmetic (IMP: [Tab][Space])
	/// Command					Parameters	Meaning 
	/// [Space][Space]	-						Addition 
	/// [Space][Tab]		-						Subtraction 
	/// [Space][LF]			-						Multiplication 
	/// [Tab][Space]		-						Integer Division 
	/// [Tab][Tab]			-						Modulo
	/// 
	/// Heap Access (IMP: [Tab][Tab])
	/// Command					Parameters	Meaning 
	/// [Space]					-						Store 
	/// [Tab]						-						Retrieve
	/// 
	/// Flow Control (IMP: [LF])
	/// Command					Parameters	Meaning 
	/// [Space][Space]	Label				Mark a location in the program 
	/// [Space][Tab]		Label				Call a subroutine 
	/// [Space][LF]			Label				Jump unconditionally to a label 
	/// [Tab][Space]		Label				Jump to a label if the top of the stack is zero 
	/// [Tab][Tab]			Label				Jump to a label if the top of the stack is negative 
	/// [Tab][LF]				-						End a subroutine and transfer control back to the caller 
	/// [LF][LF]				-						End the program
	/// 
	/// I/O (IMP: [Tab][LF])
	/// Command					Parameters	Meaning 
	/// [Space][Space]	-						Output the character at the top of the stack 
	/// [Space][Tab]		-						Output the number at the top of the stack 
	/// [Tab][Space]		-						Read a character and place it in the location given by the top of the stack 
	/// [Tab][Tab]			-						Read a number and place it in the location given by the top of the stack 
	/// </summary>
