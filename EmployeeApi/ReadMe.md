# EmployeeApi Project

## How to Run

1. Open the project in **Visual Studio 2022**.
2. Make sure **.NET 8 SDK** is installed.
3. Start the application by pressing **F5** or **Ctrl+F5**.
4. The API will run at: `https://localhost:7258`.

## API Endpoints

### GET /api/employees
Returns a list of all employees with their fields and age.

**Example Response:**
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "dateOfBirth": "1990-01-01T00:00:00",
  "educationLevel": "Bachelor",
  "age": 33
},
{
  "id": 2,
  "firstName": "Jane",
  "lastName": "Smith",
  "dateOfBirth": "1985-05-23T00:00:00",
  "educationLevel": "Master",
  "age": 38
}

### GET /api/employees/{id}
Returns a single employee by ID.

**Example Response:**
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "dateOfBirth": "1990-01-01T00:00:00",
  "educationLevel": "Bachelor",
  "age": 33
}

### POST /api/employees
Creates a new employee.

**Request Body Example:**
{
  "firstName": "Alice",
  "lastName": "Johnson",
  "dateOfBirth": "1992-08-15",
  "educationLevel": "Bachelor"
}

### PUT /api/employees/{id}
Updates an existing employee.

**Request Body Example (same as POST):**
{
  "firstName": "Alice",
  "lastName": "Johnson",
  "dateOfBirth": "1992-08-15",
  "educationLevel": "Bachelor"
}

### DELETE /api/employees/{id}
Deletes an employee by ID.

## Database
- Uses **InMemory database**.
- Seeded with sample data:
  - John Doe, 1990, Bachelor
  - Jane Smith, 1985, Master

## Notes
- Age is calculated automatically based on the employee's DateOfBirth.
- The seeded data is optional and only for testing purposes.

## How to Use
1. Make sure the project is running.
2. Use **Postman**, **Swagger UI**, or **curl** to test the endpoints.
3. You can add, update, or delete employees using the respective endpoints.
4. All data is stored in memory, so restarting the app will reset the database.