# DCIT 318 - Programming II: C# Projects

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)  
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)  
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visual%20studio&logoColor=white)

This repository contains a collection of projects developed for the **DCIT 318 - Programming II** course. Each project is designed to demonstrate proficiency in key C# concepts and modern software design principles.

## Table of Contents

- [Assignment 1: Finance Management System](#assignment-1-finance-management-system)
- [Assignment 2: Healthcare System](#assignment-2-healthcare-system)
- [Assignment 3: Warehouse Inventory Management](#assignment-3-warehouse-inventory-management)
- [Assignment 4: School Grading System](#assignment-4-school-grading-system)
- [Assignment 5: Inventory Records System](#assignment-5-inventory-records-system)
- [How to Run the Projects](#how-to-run-the-projects)
- [Author](#author)

---

## Assignment 1: Finance Management System

A console application in C# that simulates a basic finance management system. This project focuses on tracking transactions and managing different account types with an emphasis on data integrity and controlled inheritance.

### Key Concepts Implemented:
- **Interfaces (`ITransaction`)**: Defines a contract for transaction types, ensuring consistent behavior and structure.
- **Records (`Deposit`, `Withdrawal`)**: Leveraged for creating immutable transaction objects, which is critical for financial data that should not be changed after creation.
- **Sealed Classes (`SavingsAccount`)**: Used to prevent further inheritance, creating specialized and final account implementations.

### How it Works
The system allows users to create accounts and perform various transactions like deposits and withdrawals. By using records, each transaction is guaranteed to be immutable, thus protecting the integrity of the financial ledger.

---

## Assignment 2: Healthcare System

This project implements a healthcare management system for maintaining patient records and prescriptions, designed for scalability and type safety.

### Key Concepts Implemented:
- **C# Collections**:
  - `List<T>`: Used to store dynamic collections of patients and prescriptions.
  - `Dictionary<TKey, TValue>`: Employed for fast, key-based lookups of patients by their unique ID.
- **Generics**:
  - **Generic Classes**: A reusable `Repository<T>` class is implemented to abstract data operations for any model type.
  - **Generic Methods**: Methods are designed to operate on different data types while enforcing type safety at compile time.

### How it Works
The system provides functionalities to add, retrieve, and manage patient and prescription data. The generic repository pattern significantly reduces code duplication and makes the system easy to extend for other data types like appointments or medical tests.

---

## Assignment 3: Warehouse Inventory Management

A system for managing warehouse inventory, designed to handle different types of products and ensure safe, error-free operations through robust exception handling.

### Key Concepts Implemented:
- **Collections (`List<T>`, `Dictionary<TKey, TValue>`)**: To store and efficiently access inventory items.
- **Generics**: A flexible `Inventory<T>` class is used to manage different categories of products with shared logic.
- **Exception Handling**:
  - **Built-in Exceptions**: For general errors like invalid arguments.
  - **Custom Exceptions**: `ProductNotFoundException` and `InsufficientStockException` for domain-specific error conditions.

### How it Works
This system allows for adding, removing, and updating product stock levels. It uses custom exceptions to provide clear, actionable feedback when an operation fails, such as attempting to sell a product that is out of stock or trying to find a product that doesn't exist.

---

## Assignment 4: School Grading System

This project reads student data from a `.txt` file, validates it, assigns grades based on scores, and writes a clean, formatted summary report to a new file.

### Key Concepts Implemented:
- **File I/O**: `StreamReader` and `StreamWriter` are used for robust file reading and writing operations.
- **Data Validation**: Input data is parsed and validated to ensure it adheres to the expected format (e.g., ID,Name,Score).
- **Exception Handling**: Uses `try-catch` blocks to gracefully handle `FileNotFoundException`, `FormatException`, and other potential runtime errors.

### How it Works
The program processes a source text file line by line. Each line is expected to contain a student's ID, full name, and score, separated by commas. The program validates this data, calculates a grade, and generates a summary report file with organized results, logging any malformed lines.

---

## Assignment 5: Inventory Records System

An inventory management system that showcases the use of C# records for immutable data representation, generics for reusable data logic, and file operations for persistence.

### Key Concepts Implemented:
- **C# Records**: To define `InventoryItem` as an immutable data structure, which helps prevent accidental data modification and simplifies equality checks.
- **Generics**: A generic `InventoryManager<T>` class is created to handle inventory operations for any item type.
- **File Operations**: The system can save the current inventory state to a file (e.g., JSON) and load it back, ensuring data persistence across sessions.

### How it Works
The system uses immutable records to represent inventory items. A generic manager class handles all business logic. The entire inventory can be serialized to a JSON file for storage and deserialized to reload the application state, providing a simple data persistence mechanism.

---

## How to Run the Projects

### 1. Clone the Repository
```bash
git clone https://github.com/YOUR_USERNAME/dcit318-assignment3-11004310.git
