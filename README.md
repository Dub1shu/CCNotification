# CCNotification

A notification system for Claude.

## Description

This project provides notification functionality for Claude Code, displaying Windows Toast notifications when waiting for user input or when a session is completed.

## Getting Started

### Prerequisites

- .NET SDK

### Installation

1. Clone the repository
2. Restore dependencies
3. Build the project

## Usage

Add the path to the application executable in your Claude Code `settings.json`:

- Project Setting
    `.claude/settings.json`
- User Setting
    `~/.claude/settings.json`

```json
  "hooks": {
    "Notification": [
      {
        "matcher": "",
        "hooks": [
          {
            "type": "command",
            "command": "\"path\\to\\Claude Code Notification.exe\""
          }
        ]
      }
    ],
    "Stop": [
      {
        "matcher": "",
        "hooks": [
          {
            "type": "command",
            "command": "\"path\\to\\Claude Code Notification.exe\""
          }
        ]
      }
    ]
  }
```

## Copyright

Claude Code and the application icon are © Anthropic. All rights reserved.

## License

MIT License
