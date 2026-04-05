# LibrarySystem APIs

`LibrarySystem.APIs` is an ASP.NET Core Web API project targeting `.NET 8`.

It provides full asynchronous CRUD endpoints for:

- `Author`
- `Book`
- `Borrower`
- `Loan`

The project uses:

- `Entity Framework Core`
- `EF Core InMemory` provider
- `DTOs` for request/response models

## Entity Relationships

- One-to-Many: `Author` -> `Book`
- Many-to-Many: `Book` <-> `Borrower` through `Loan`
- `Loan` uses a composite key: `BookId + BorrowerId`

## Project Structure

- `LibrarySystem.APIs/Controllers` - API controllers and CRUD endpoints
- `LibrarySystem.APIs/Models` - entity models
- `LibrarySystem.APIs/Dtos` - request/response DTOs
- `LibrarySystem.APIs/Data` - `LibraryDbContext` and relationship mappings

## API Endpoints

### Authors

- `GET /api/authors`
- `GET /api/authors/{id}`
- `POST /api/authors`
- `PUT /api/authors/{id}`
- `DELETE /api/authors/{id}`

### Books

- `GET /api/books`
- `GET /api/books/{id}`
- `POST /api/books`
- `PUT /api/books/{id}`
- `DELETE /api/books/{id}`

### Borrowers

- `GET /api/borrowers`
- `GET /api/borrowers/{id}`
- `POST /api/borrowers`
- `PUT /api/borrowers/{id}`
- `DELETE /api/borrowers/{id}`

### Loans

- `GET /api/loans`
- `GET /api/loans/{bookId}/{borrowerId}`
- `POST /api/loans`
- `PUT /api/loans/{bookId}/{borrowerId}`
- `DELETE /api/loans/{bookId}/{borrowerId}`

## Run the Project

From the workspace root:

1. `dotnet restore`
2. `dotnet run --project LibrarySystem.APIs`

Swagger UI is enabled in Development mode.

## Example JSON Payloads

### Create Author

`POST /api/authors`

```json
{
  "name": "George Orwell",
  "birthDate": "1903-06-25"
}
```

### Create Book

`POST /api/books`

```json
{
  "title": "1984",
  "isbn": "9780451524935",
  "authorId": 1
}
```

### Create Borrower

`POST /api/borrowers`

```json
{
  "name": "John Doe",
  "membershipDate": "2025-01-10"
}
```

### Create Loan

`POST /api/loans`

```json
{
  "bookId": 1,
  "borrowerId": 1,
  "loanDate": "2026-01-01T10:00:00Z",
  "returnDate": null
}
```
