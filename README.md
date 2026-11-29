# Apartment Visitor Log

A Windows desktop application for managing apartment visitor and delivery entry details through a structured, form-based workflow.

## Overview

**Apartment Visitor Log** is a C# Windows Forms application designed to organize visitor and delivery-related information for apartment settings. It provides a guided interface for entering contact details, apartment information, and the purpose of a visit, with an administrative interface for managing records.

The project focuses on simplifying visitor information entry and providing a basic digital alternative to manually maintained visitor registers.

## Project Objectives

- Organize visitor and delivery entry information.
- Capture contact details and apartment information.
- Record the purpose of a visit.
- Provide a structured workflow for entering and managing information.
- Support an administrative view for record management.

## Features

- **Visitor and delivery information** – Enter information associated with apartment visits and deliveries.
- **Contact detail entry** – Capture names, phone numbers, and other required contact information.
- **Visit purpose selection** – Select predefined purposes such as visitor, delivery, maintenance, or specify another purpose.
- **Apartment details** – Record apartment name and unit number.
- **Form-based workflow** – Navigate through multiple forms for structured information entry.
- **Administrative interface** – Includes a separate administration form for management-related operations.

## Application Workflow

The application uses a multi-form Windows desktop interface to guide users through the information-entry process.

1. Enter the required contact details.
2. Provide apartment and unit information.
3. Select or specify the purpose of the visit.
4. Continue through the application's forms.
5. Use the administrative interface for relevant management operations.

## Tools & Technologies

- **C#** – Application logic and form handling.
- **Windows Forms (WinForms)** – Desktop user interface.
- **.NET Framework 4.8** – Application framework.
- **SQLite** – Database technology included in the project dependencies.

## Repository Structure

| File / Component | Description |
|---|---|
| `Program.cs` | Application entry point |
| `Form1.cs` – `Form6.cs` | Application forms and workflow |
| `FormAdmin.cs` | Administrative interface |
| `DeliveryDetails.cs` | Delivery and information data model |
| `DataStore.cs` | Shared in-memory data store |
| `Apartmentvisitorlog.csproj` | C# project configuration |
| `Apartmentvisitorlog.sln` | Visual Studio solution |

## Getting Started

### Prerequisites

- Windows
- Visual Studio with Windows Forms and .NET Framework 4.8 development support

### Setup

1. Clone the repository.

   ```bash
   git clone https://github.com/carolpinto-debug/Apartment-visitor-log.git
   ```

2. Open `Apartmentvisitorlog.sln` in Visual Studio.

3. Allow the project dependencies to load or restore if required.

4. Build the solution.

5. Run the application from Visual Studio.

## Project Scope

This project is a desktop-based implementation of an apartment visitor and delivery information workflow. It demonstrates form-based application development, user input handling, validation, navigation between forms, and the organization of application data.

It is a project-level implementation and is not intended to represent a production-ready apartment security, access-control, or surveillance system.

## Future Improvements

- Persistent visitor records across application sessions.
- Search and filtering of visitor entries.
- Improved record-management and reporting features.
- Stronger input validation and data protection.
- Refined user interface and usability.

---

**Built with C# and Windows Forms.**
