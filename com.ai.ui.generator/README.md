# AI UI Generator for Unity

A Unity Editor extension that generates UI Toolkit modules (UXML, USS, C#) using AI (OpenAI or Google Gemini).

## Features

*   **AI Providers**: Support for OpenAI (GPT-4o) and Google Gemini (1.5 Flash).
*   **Modes**:
    *   **Auto**: AI decides the best architecture.
    *   **MVP**: Generates Model-View-Presenter code.
    *   **MVVM**: Generates Model-View-ViewModel code.
    *   **Custom**: Allows you to provide your own code example as a reference.
*   **One-Click Generation**: Creates `.uxml`, `.uss`, and `.cs` files automatically.

## Installation

1.  Open Unity Package Manager.
2.  Click "+" -> "Add package from disk...".
3.  Select the `package.json` file in the `com.ai.ui.generator` folder.

## Setup

1.  Go to **Edit -> Project Settings -> AI UI Generator**.
2.  Enter your API Key for OpenAI or Gemini.

## Usage

1.  Open the tool via **Tools -> AI UI Generator**.
2.  Select your Provider (OpenAI or Gemini).
3.  Select your Architecture Mode.
4.  (Optional) If using **Custom** mode, paste your reference code.
5.  Enter a module name (e.g., `InventoryScreen`).
6.  Describe what you want (e.g., "A responsive inventory grid with a close button and title").
7.  Click **Generate UI Module**.

The files will be generated in `Assets/GeneratedUI/{ModuleName}/`.
