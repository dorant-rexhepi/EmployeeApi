# EmployeeApi

A simple RESTful API for managing employee data, built with **.NET 8**.

---

## Overview

This API allows you to **create, read, update, and delete employees**. Data is stored in memory for testing purposes and reset on each run.

---

## Features

- List all employees (`GET /api/employees`)  
- Get employee by ID (`GET /api/employees/{id}`)  
- Add a new employee (`POST /api/employees`)  
- Update an employee (`PUT /api/employees/{id}`)  
- Delete an employee (`DELETE /api/employees/{id}`)  

---

## Getting Started

1. Open the project in **Visual Studio 2022**  
2. Make sure **.NET 8 SDK** is installed  
3. Run the project (F5 or Ctrl+F5)  
4. The API will be available at `https://localhost:7258`  

Use **Postman**, **Swagger UI**, or **curl** to test the endpoints.

---

## Sample Data

- John Doe, 1990, Bachelor  
- Jane Smith, 1985, Master  

Age is calculated automatically based on the date of birth.

---

## License

Open-source and free to use.
