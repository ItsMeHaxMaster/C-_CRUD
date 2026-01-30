# C# CRUD Application - Women Management System

A Windows Forms application built with .NET 9 that provides full CRUD (Create, Read, Update, Delete) operations for managing women's contact information through a REST API.

## Features

- ? **Create** - Add new women records
- ? **Read** - View all women in a list with details
- ? **Update** - Edit existing women records
- ? **Delete** - Remove women records with confirmation
- ??? **Profile Pictures** - Automatically displays profile images from randomuser.me API
- ?? **Data Binding** - Real-time UI updates with BindingList

## Technology Stack

- **Framework**: .NET 9
- **Language**: C# 13.0
- **UI**: Windows Forms
- **HTTP Client**: HttpClient for REST API calls
- **Serialization**: System.Text.Json
- **Dependencies**: Newtonsoft.Json (v13.0.4)

## Project Structure

```
Boros_backend/
??? Models/
?   ??? Womens.cs          # Data model with JSON serialization
??? Form1.cs               # Main form logic (CRUD operations)
??? Form1.Designer.cs      # UI designer code
??? Program.cs             # Application entry point
??? Properties/
    ??? Settings.settings  # Application settings (API key)
```

## Configuration

The application uses Application Settings for configuration:

1. Open the project in Visual Studio
2. Navigate to `Properties\Settings.settings`
3. Add your API endpoint:
   - **Name**: `api_key`
   - **Type**: String
   - **Scope**: Application or User
   - **Value**: Your REST API base URL (e.g., `https://api.example.com/women`)

## Data Model

The `Women` class includes:
- `Id` (long) - Unique identifier
- `Name` (string) - Full name
- `Phone` (string) - Phone number
- `Single` (bool) - Relationship status
- `Location` (string) - Address/location
- `imgUrl` (string) - Auto-generated profile image URL

## API Requirements

The application expects a REST API with the following endpoints:

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | Get all women records |
| POST | `/` | Create a new woman record |
| PUT | `/{id}` | Update an existing woman record |
| DELETE | `/{id}` | Delete a woman record |

### Expected JSON Format

```json
[
  {
    "id": 1,
    "Name": "Jane Doe",
    "Phone": "+1234567890",
    "Single": true,
    "Location": "New York, NY"
  }
]
```

## How to Run

1. Clone the repository:
   ```bash
   git clone https://github.com/ItsMeHaxMaster/C-_CRUD.git
   cd Boros_backend
   ```

2. Open the solution in Visual Studio 2022 or later

3. Configure your API endpoint in `Properties\Settings.settings`

4. Build and run the application (F5)

## Usage

### Viewing Records
- All women records are displayed in the left listbox
- Select any record to view details in the center panel
- Profile picture appears on the right

### Creating a New Record
1. Fill in the Name, Phone, Location fields
2. Check/uncheck the "Is single?" checkbox
3. Click the **Create** button
4. The new record will be added to the list

### Updating a Record
1. Select a record from the list
2. Modify the fields as needed
3. Click the **Update** button
4. Changes will be saved and reflected in the list

### Deleting a Record
1. Select a record from the list
2. Click the **Delete** button
3. Confirm the deletion in the popup dialog
4. The record will be removed from the list

## Error Handling

The application includes comprehensive error handling:
- Network errors during API calls
- Invalid input validation
- Serialization/deserialization errors
- User-friendly error messages via MessageBox

## Building from Source

```bash
# Restore NuGet packages
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run --project Boros_backend/Boros_backend.csproj
```

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## License

This project is open source and available under the [MIT License](LICENSE).

## Author

**HaxMaster**
- GitHub: [@ItsMeHaxMaster](https://github.com/ItsMeHaxMaster)

## Acknowledgments

- Profile images provided by [Random User Generator](https://randomuser.me/)
- Built with .NET 9 and Windows Forms
