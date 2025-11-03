# 🤖 AI Code Reviewer using Microsoft Agent Framework (Preview)

This project demonstrates how to build a simple **C# Code Review Agent** using the new **Microsoft Agent Framework (Preview)**.  
The agent analyzes a C# source file and provides a structured code-quality review powered by **OpenAI/GitHub Models**.

---

## 🧩 What is Microsoft Agent Framework (Preview)?

The **Microsoft Agent Framework** is a new SDK that enables you to create **AI agents** — self-contained, goal-oriented components that can interact, reason, and collaborate.  
It brings AI orchestration **natively into .NET** using simple abstractions like:

- **Agents** – specialized AI components with instructions, roles, and objectives.  
- **Workflows** – orchestrations that let multiple agents act sequentially or collaboratively.  
- **Providers** – connectors to models like OpenAI, GitHub Models, or Azure OpenAI.

---

## ⚙️ Project Overview

This sample defines a single agent — a **Code Quality Reviewer** — that:
- Reads a local `.cs` file  
- Reviews it for readability, maintainability, and clean-code practices  
- Outputs a **Quality Rating** and **Feedback Summary**

---

## 📁 Folder Structure
```
AgentCodeReview/
│
├── Program.cs # Main code that builds and runs the workflow
├── MyService.cs # Sample code to review
└── README.md # Documentation (this file)
```

---

## 🧠 How It Works

1. The app initializes a **ChatClient** using the `Microsoft.Extensions.AI` abstraction.  
2. A **Quality Reviewer Agent** is defined with a specific instruction prompt.  
3. The agent is wrapped into a **sequential workflow** using `AgentWorkflowBuilder`.  
4. The workflow runs the review process on the given C# file and prints feedback.

---

## 🚀 Step-by-Step Setup

### 1️⃣ Prerequisites

- .NET 8.0 or later  
- An **API key** for GitHub Models, OpenAI, or Azure OpenAI  
- Internet access to reach the model endpoint  

### 2️⃣ Create the Project

```bash
dotnet new console -n AgentCodeReview
cd AgentCodeReview
```
3️⃣ Install Required Packages

⚠️ Microsoft Agent Framework is in preview, so always check the latest versions.

```
dotnet add package Microsoft.Agents.AI --prerelease
dotnet add package Microsoft.Agents.AI.Workflows --prerelease
dotnet add package Microsoft.Extensions.AI
dotnet add package OpenAI
```

4️⃣ Set Environment Variables
```
# macOS/Linux
export AGENT_MODEL_KEY="your_api_key_here"
export AGENT_MODEL_ENDPOINT="https://models.github.ai/inference"

# Windows PowerShell
$env:AGENT_MODEL_KEY="your_api_key_here"
$env:AGENT_MODEL_ENDPOINT="https://models.github.ai/inference"
```

5️⃣ Add a Sample File to Review

Create a file named MyService.cs:

```
namespace DemoApp.Services;

public class MyService
{
    public int Counter { get; set; } = 0;
}
```

Run the App
```dotnet run```

✅ Expected Output
```
=== Code Review Summary ===
Quality: Excellent
Feedback: Code is clean, simple, and adheres to naming and SRP principles.
```

