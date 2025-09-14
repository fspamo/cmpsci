using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class CommandLine : MonoBehaviour
{
    public TMP_Text consoleText; // Assign your single TMP_Text
    private string currentInput = "";
    private List<string> consoleLines = new List<string>();
    private int maxConsoleLines = 20; // Prevent console from growing indefinitely

    void Update()
    {
        // Capture input more robustly
        foreach (char c in Input.inputString)
        {
            if (c == '\b') // backspace
            {
                if (currentInput.Length > 0)
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);
            }
            else if (c == '\n' || c == '\r') // enter
            {
                if (!string.IsNullOrWhiteSpace(currentInput))
                {
                    ProcessCommand(currentInput);
                    currentInput = "";
                }
            }
            else if (char.IsLetterOrDigit(c) || char.IsPunctuation(c) || c == ' ')
            {
                currentInput += c;
            }
        }

        // Update console display
        UpdateConsoleDisplay();
    }

    void UpdateConsoleDisplay()
    {
        // Maintain a fixed number of lines
        if (consoleLines.Count > maxConsoleLines)
        {
            consoleLines.RemoveAt(0);
        }

        // Construct console text with current input
        string displayText = string.Join("\n", consoleLines);
        displayText += "\n> " + currentInput;

        consoleText.text = displayText;
    }
    void ClearConsole()
    {
        consoleLines.Clear(); // Clears the list of console lines
        consoleText.text = ""; // Clears the text display
    }
    void ProcessCommand(string input)
    {
        // ClearConsole();
        // Add the input to console lines
        AddConsoleLine("> " + input);

        string[] args = input.Trim().Split(' ');
        string command = args[0].ToLower();

        switch (command)
        {
            case "buy":
                HandleBuyCommand(args);
                break;
            case "sensor":
                HandleSensorCommand(args);
                break;
            case "clear":
                ClearConsole();
                break;
            case "help":
                AddConsoleLine("Commands: buy, help");
                break;
            default:
                AddConsoleLine("Unknown command.");
                break;
        }
    }

    void HandleBuyCommand(string[] args)
    {
        if (args.Length < 3)
        {
            AddConsoleLine("Usage: buy [item] [quantity]");
            return;
        }

        try
        {
            string item = args[1];
            int quantity = int.Parse(args[2]);
            AddConsoleLine($"Buying {quantity} of {item}");
        }
        catch
        {
            AddConsoleLine("Invalid buy command format.");
        }
    }
    void HandleSensorCommand(string[] args)
    {
        if (args.Length < 3)
        {
            AddConsoleLine("Usage: buy [item] [quantity]");
            return;
        }

        try
        {
            string anomaly = args[1];
            int roomNumber = int.Parse(args[2]);
            AddConsoleLine($"Disabling {anomaly} in door number {roomNumber}.");
        }
        catch
        {
            AddConsoleLine("Invalid sensor command format.");
        }
    }
    void AddConsoleLine(string line)
    {
        consoleLines.Add(line);
    }
}
