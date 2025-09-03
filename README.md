# Residential Expense Control System

A complete system for managing household expenses developed with modern architecture, allowing person registration, transaction control and detailed financial reporting.

## 🎯 Features

### People Management
- ✅ Person registration with name and age
- ✅ Complete listing of registered people
- ✅ Person removal (with automatic deletion of their transactions)
- ✅ Required data validation

### Transaction Control
- ✅ Income and expense recording
- ✅ Transaction association to specific people
- ✅ Validation: people under 18 can only register expenses
- ✅ Required positive value validation
- ✅ Complete transaction history

### Financial Reports
- ✅ Individual balance per person (income, expenses, balance)
- ✅ General system totals consolidation
- ✅ Visual interface with monetary formatting
- ✅ Financial health indicators

## 🏗️ System Architecture

### Backend (.NET 8 / C#)
```
Backend/
├── Controllers/          # REST API endpoints
├── Services/            # Business logic and validations
├── Repositories/        # Data access layer
├── Models/             # Domain entities
├── DTOs/              # Data transfer objects
└── Program.cs         # Application configuration
```

**Technical characteristics:**
- Layered architecture with clear separation of concerns
- Native .NET dependency injection
- Thread-safe in-memory storage for development
- Automatic documentation via Swagger/OpenAPI
- CORS configured for frontend integration
- Robust validations across multiple layers

### Frontend (React 18 / TypeScript)
```
Frontend/src/
├── components/         # Reusable components
├── pages/             # Main application pages
├── services/          # Backend API communication
├── types/            # TypeScript definitions
└── App.tsx          # Main component
```

**Technical characteristics:**
- TypeScript for strong typing and better DX
- Functional components with React Hooks
- Local state managed via useState/useEffect
- Responsive design with custom CSS
- Synchronous validations on frontend and backend
- Intuitive and accessible interface

## 🚀 How to Run

### Prerequisites
- .NET 8 SDK
- Node.js 16+ 
- npm or yarn
- Git (to clone the repository)

### 1. Cloning the Repository
```bash
git clone https://github.com/pasblinn/ERPMAXIPROD-Challenge.git
cd ERPMAXIPROD-Challenge
```

### 2. Running the Backend
```bash
cd Backend
dotnet restore
dotnet run
```
- API available at: `http://localhost:5000`
- Swagger documentation: `http://localhost:5000/swagger`

### 3. Running the Frontend
```bash
cd Frontend
npm install
npm start
```
- Application available at: `http://localhost:3000`

### 4. Automatic Startup Scripts

For convenience, the project includes startup scripts:

**Start Backend:**
```bash
./start-backend.sh
```

**Start Frontend:**
```bash
./start-frontend.sh
```

**Start Complete System:**
```bash
./run-system.sh
```

## 📋 Business Rules

### Implemented Validations
1. **Unique Identification**: Automatic sequential IDs for people and transactions
2. **Age Restriction**: People under 18 can only register expenses
3. **Referential Integrity**: Cascade deletion (person → transactions)
4. **Data Validation**: Values must be positive, required fields
5. **Consistency**: Validations on both frontend and backend

### Transaction Types
- **Income**: Entry values (salaries, sales, etc.)
- **Expenses**: Exit values (bills, purchases, etc.)

## 🔧 API Endpoints

### People Management
| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/persons` | List all people |
| `GET` | `/api/persons/{id}` | Get person by ID |
| `POST` | `/api/persons` | Create new person |
| `DELETE` | `/api/persons/{id}` | Remove person and transactions |

### Transaction Management
| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/transactions` | List all transactions |
| `GET` | `/api/transactions/person/{personId}` | Transactions of a person |
| `POST` | `/api/transactions` | Create new transaction |

### Reports
| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/reports/general` | Consolidated financial report |

## 💡 Usage Examples

### Creating a Person
```json
POST /api/persons
{
  "name": "John Silva",
  "age": 25
}
```

### Recording a Transaction
```json
POST /api/transactions
{
  "description": "Monthly Salary",
  "amount": 3500.00,
  "type": 1,
  "personId": 1
}
```

### Viewing Reports
```json
GET /api/reports/general
{
  "totalIncome": 3500.00,
  "totalExpenses": 1200.00,
  "netBalance": 2300.00,
  "personReports": [...]
}
```

## 🛠️ Technologies Used

### Backend
- **.NET 8**: Main framework
- **ASP.NET Core**: Web API
- **Swagger/OpenAPI**: Automatic documentation
- **C#**: Programming language

### Frontend
- **React 18**: UI library
- **TypeScript**: Static typing
- **CSS3**: Custom styling
- **HTML5**: Semantic structure

### Development Tools
- **Git**: Version control
- **npm**: Node.js package management
- **NuGet**: .NET package management

## 📊 Data Structure

### Person
```typescript
interface Person {
  id: number;
  name: string;
  age: number;
}
```

### Transaction
```typescript
interface Transaction {
  id: number;
  description: string;
  amount: number;
  type: TransactionType; // 0: Expense, 1: Income
  personId: number;
  createdAt: Date;
}
```

## 🔐 Security Considerations

- Multi-layer validations (frontend + backend)
- User input sanitization
- Properly configured CORS
- Rigorous data type validation
- Consistent error handling

## 📈 Future Improvements

- **Persistence**: Database integration (SQL Server, PostgreSQL)
- **Authentication**: Login system and access control
- **Categorization**: Transaction classification by categories
- **Advanced Reports**: Charts and temporal analysis
- **API Pagination**: Support for large data volumes
- **Notifications**: Alerts for goals and spending limits
- **Export**: Reports in PDF, Excel, CSV formats
- **Responsiveness**: Mobile device optimization

## 📝 License

This project is under the MIT license. See the [LICENSE](LICENSE) file for more details.

## 👨‍💻 Development

System developed following best practices of:
- Clean Code and SOLID principles
- Layered architecture
- Testing and validations
- Technical documentation
- Git version control

---

**Project Status**: ✅ Functional and Production Ready