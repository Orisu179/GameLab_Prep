# `/log` — Print a message

Use `/log` to check whether the game received your input or to mark a moment in a play session. It prints one message in **Window → General → Console** without changing game state.

[LogCommand.asset](../../../../GameData/Utilities/ConsoleCommands/LogCommand.asset) uses [LogLogic](LogLogic.cs). It has no extra logic settings.

## Examples

| Type in the game | Unity Console output | Meaning |
| --- | --- | --- |
| `/log hey` | `hey` | A single word passes through unchanged. |
| `/log Starting day 3` | `Starting day 3` | Everything after the command becomes one message. |
| `/LOG Ball A ready!` | `Ball A ready!` | The command ignores case. The message keeps its capitalization and punctuation. |
| `/log one   two` | `one two` | The parser collapses repeated spaces. |
| `/log "hello world"` | `"hello world"` | Quotes print literally. You can omit them for multiword messages. |
| `/log /gravity 9` | `/gravity 9` | A command inside the message is plain text. Gravity stays unchanged. |
| `/log` | An empty log entry | No message was supplied. |

## If the output is missing

Try `/log hey` in Play Mode and press **Enter**. In the Unity Console, enable ordinary log messages and clear any search filter. If **Collapse** is on, repeated messages can share a row. The in-game field clears after submission.

[Developer console](../README.md) · [LogLogic.cs](LogLogic.cs)
