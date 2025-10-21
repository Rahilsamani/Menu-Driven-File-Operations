
# 📁 File Operations Menu App (C# Console)

A **feature-rich C# console application** for performing various file operations like reading, writing, appending, copying, moving, renaming, and deleting files — all through an interactive **menu-driven interface**.  

This project demonstrates a deep understanding of **FileStream**, **StreamWriter**, and **asynchronous I/O operations** in .NET.

---

## 🧠 Overview

This console app allows users to seamlessly manage text or binary files directly from the terminal using a clean and intuitive menu.  
You can perform almost every file manipulation task — from creating and appending files to reading and copying them — with simple numbered commands.

---

## ⚙️ Features

✅ Read file content (supports async reading)  
✅ Write new content to file (using async stream writing)  
✅ Append content to existing files  
✅ Copy files between directories  
✅ Rename files dynamically  
✅ Create new empty files  
✅ Delete files safely  
✅ Move files to another directory  
✅ Append and read (async combined operation)  
✅ Write and read (async combined operation)  
✅ Input validation and smooth user experience  

---

## 🧩 Tech Stack

| Category | Technology |
|-----------|-------------|
| **Language** | C# (.NET 8 / .NET 7 compatible) |
| **Framework** | .NET Console Application |
| **Concepts** | FileStream, StreamWriter, Async/Await, FileInfo, Input Validation |
| **IDE** | Visual Studio / VS Code |

---

## 🚀 Getting Started

### 🔧 Prerequisites

* [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
* Any IDE (Visual Studio / Visual Studio Code)

### ⚙️ Setup & Run

```bash
# Clone the repository
git clone https://github.com/Rahilsamani/Menu-Driven-File-Operations.git

# Navigate to the project directory
cd Menu-Driven-File-Operations

# Run the application
dotnet run
```

---

## 🧮 Menu Options

| Option | Description                  |
| -----: | ---------------------------- |
|      1 | Read file data               |
|      2 | Write new data to file       |
|      3 | Append data to file          |
|      4 | Copy file                    |
|      5 | Rename file                  |
|      6 | Create an empty file         |
|      7 | Delete file                  |
|      8 | Move file                    |
|      9 | Append and read file (async) |
|     10 | Write and read file (async)  |

---

## 💡 Learning Outcomes

* Practical use of **FileStream**, **StreamWriter**, and **StreamReader**
* Implementation of **async/await** for file I/O
* Understanding **error handling** and **input validation**
* File metadata handling via **FileInfo**
* Menu-driven console design patterns
