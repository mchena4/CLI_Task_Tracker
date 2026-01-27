# Task Tracker CLI

A simple, command-line interface (CLI) tool built with **C#** and **.NET** to track your day-to-day tasks.  

## Features

- **Add** new tasks.
- **Update** and **Delete** tasks.
- **Mark** tasks as _in-progress_ or _done_.
- **List** all tasks or filter by status (`done`, `todo`, `in-progress`).
- **Data Persistence**: Tasks are saved locally in a JSON file.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (Version 6.0 or higher recommended).

## 📦 Installation & Setup

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/USER/CLI_task_tracker.git](https://github.com/USER/CLI_task_tracker.git)
   cd CLI_task_tracker

2. **Build the project:**
   ```bash
   dotnet build

3. **Run directly:**
    ```bash
    dotnet run -- list

4. **Optional (Create a global executable):**
    ```bash
    # Publish for Linux
    dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true -o publish

    # Move to bin folder
    sudo mv ./publish/TaskTracker /usr/local/bin/task-cli

    # Now you can use it anywhere!
    task-cli list

## Usage examples:

```bash 
- Add a new task
task-cli add "Buy groceries"

- List all tasks
task-cli list

- List only completed tasks
task-cli list done

- Update a task description
task-cli update 1 "Buy groceries and cook dinner"

- Mark a task as in progress
task-cli mark-in-progress 1

- View commands
task-cli help