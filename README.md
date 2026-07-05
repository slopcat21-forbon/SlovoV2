# SlovoV2

**SlovoV2** is a modern project manager for working with text documents. It provides functionality for creating, editing, and managing projects consisting of chapters and sections.

## Features

- **Project Management**: Create, edit, save, and load text-based projects
- **Chapter Organization**: Add, remove, reorder, and edit chapters within a project
- **Rich Text Editing**: Full chapter content editor with word and character count
- **Project Statistics**: Automatic calculation of total word count, character count, and chapter count
- **Data Persistence**: Save and load projects in JSON format (`.slovoproj` files)
- **Localization**: Full support for Russian and English languages
- **Validation**: Built-in data validation for projects, chapters, and file paths
- **Modern UI**: Clean, intuitive WPF interface with MVVM architecture

## Architecture

The project follows the **MVVM (Model-View-ViewModel)** pattern with a clean layered architecture:

```
SlovoV2/
├── Models/          # Data models (Project, Chapter, ProjectMeta)
├── Services/        # Business logic (ProjectManager, FileService, ValidationService, LocalizationService)
├── ViewModels/      # UI state and commands (MainViewModel, NewProjectViewModel)
├── Views/           # WPF windows and dialogs (NewProjectDialog)
├── Controllers/     # Coordination layer (MainController, ChapterController, FileController)
└── Resources/       # Application resources
```

### Models

- **`Project`** — The root entity containing metadata and a collection of chapters
- **`ProjectMeta`** — Metadata including name, author, description, version, dates, and statistics
- **`Chapter`** — A single chapter with title, content, status (Draft/InProgress/Completed/Archived), and notes

### Services

- **`ProjectManager`** — Central service for project lifecycle management (create, save, load, chapter operations)
- **`FileService`** — Handles JSON serialization/deserialization for project persistence
- **`ValidationService`** — Validates projects, chapters, metadata, and file paths
- **`LocalizationService`** — Provides localized strings for Russian (`ru-RU`) and English (`en-US`)

### ViewModels

- **`MainViewModel`** — Main window ViewModel with commands for all project operations
- **`NewProjectViewModel`** — Dialog ViewModel for creating new projects
- **`ChapterViewModel`** — Wrapper for chapter display in the UI

### Controllers

- **`MainController`** — Coordinates between services and provides a simplified API
- **`ChapterController`** — Manages chapter-specific operations
- **`FileController`** — Handles file operations with validation

## Getting Started

### Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) or higher
- Windows 10/11 (required for WPF)

### Build and Run

```bash
# Clone the repository
git clone https://github.com/yourusername/SlovoV2.git
cd SlovoV2

# Build the solution
dotnet build

# Run the application
dotnet run --project SlovoV2

# Run tests
dotnet test
```

### Usage

1. **Create a new project**: Click `File → New Project` or press `Ctrl+N`
2. **Add chapters**: Click the "Add Chapter" button or press `Ctrl+Shift+N`
3. **Edit content**: Select a chapter and type in the editor panel
4. **Save your project**: Click `File → Save` or press `Ctrl+S`
5. **Open existing projects**: Click `File → Open` or press `Ctrl+O`
6. **Switch language**: Click `View → Language` or the language button in the toolbar

## Project File Format

Projects are saved as JSON files with the `.slovoproj` extension:

```json
{
  "meta": {
    "id": "guid",
    "name": "Project Name",
    "author": "Author Name",
    "description": "Project description",
    "createdAt": "2024-01-01T00:00:00Z",
    "modifiedAt": "2024-01-01T00:00:00Z",
    "version": "1.0.0",
    "language": "ru-RU",
    "totalWordCount": 0,
    "totalCharacterCount": 0
  },
  "chapters": [
    {
      "id": "guid",
      "title": "Chapter Title",
      "content": "Chapter content...",
      "orderIndex": 0,
      "status": 0,
      "createdAt": "2024-01-01T00:00:00Z",
      "modifiedAt": "2024-01-01T00:00:00Z",
      "notes": ""
    }
  ]
}
```

## Testing

The project includes comprehensive unit tests using **xUnit**:

```bash
dotnet test
```

Test coverage includes:
- **Model tests**: Creation, manipulation, and validation of data models
- **Service tests**: Project management, file I/O, validation, and localization
- **Controller tests**: All controller operations and edge cases

## Localization

SlovoV2 supports two languages:
- **Russian** (`ru-RU`) — Default
- **English** (`en-US`)

The language can be switched at runtime via the View menu or toolbar button.

## Project Structure

```
SlovoV2/
├── SlovoV2/                    # Main WPF application
│   ├── Models/                 # Data models
│   │   ├── Project.cs
│   │   ├── ProjectMeta.cs
│   │   └── Chapter.cs
│   ├── Services/               # Business logic services
│   │   ├── ProjectManager.cs
│   │   ├── FileService.cs
│   │   ├── ValidationService.cs
│   │   └── LocalizationService.cs
│   ├── ViewModels/             # MVVM ViewModels
│   │   ├── BaseViewModel.cs
│   │   ├── MainViewModel.cs
│   │   └── NewProjectViewModel.cs
│   ├── Views/                  # WPF Views
│   │   └── NewProjectDialog.xaml
│   ├── Controllers/            # Controllers
│   │   ├── MainController.cs
│   │   ├── ChapterController.cs
│   │   └── FileController.cs
│   ├── MainWindow.xaml         # Main application window
│   └── App.xaml                # Application entry point
├── SlovoV2.Tests/              # Unit tests
│   ├── ModelsTests.cs
│   ├── ServicesTests.cs
│   └── ControllersTests.cs
└── README.md
```

## License

This project is licensed under the MIT License.