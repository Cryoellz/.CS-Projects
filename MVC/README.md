# **APPLICATION DEVELOPMENT ACTIVITY 2**
## Yuan Dominique T. Biong
## BSCS 2-3

> In this activity, we are assigned to create an ASP.NET Core MVC application named StudentManagementSystem. The app shows a registration form for a student's full name, course, year level, and email.
It validates the input, stores the valid records in memory while the app is running, then displays the registered students in a table.

## How to Open and Run the Project
 
### Requirements
 
> - Visual Studio with the **ASP.NET and web development** workload installed
> - **.NET 10 SDK** (installed together with the latest Visual Studio)
 
### Opening the project
 
> 1. Extract the project folder (ZIP file).
> 2. Open the folder and double-click `StudentManagementSystem.sln`. This opens the project in Visual Studio.
> 3. Wait for Visual Studio to finish loading. In **Solution Explorer**, you should see the `Controllers`, `Models`, `Services`, and `Views` folders.
 
### Running the project
 
> 1. At the top toolbar, make sure the configuration is **Debug** and the launch profile is **https**.
> 2. Click the green **https** button (or press **F5**) to run the app.
> 3. If Visual Studio asks to trust the HTTPS development certificate, click **Yes**.
> 4. The browser opens on the **Registered Students** page, showing "No students registered yet."
> 5. Click **Register New Student** to open the registration form.

---

### 1. `Student` (Models/Student.cs)

```csharp
public class Student
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Course { get; set; } = string.Empty;
    public int YearLevel { get; set; }
    public string Email { get; set; } = string.Empty;
}
```

> This is the model. It holds the data of one student, with the five properties required by the activity. The `= string.Empty` gives the strings a default value so they are never `null`.

---

### 2. Validation attributes

```csharp
[Required(ErrorMessage = "Full name is required.")]
[Display(Name = "Full Name")]
public string FullName { get; set; } = string.Empty;

[Required(ErrorMessage = "Year level is required.")]
[Range(1, 4, ErrorMessage = "Year level must be between 1 and 4.")]
[Display(Name = "Year Level")]
public int YearLevel { get; set; }

[Required(ErrorMessage = "Email is required.")]
[EmailAddress(ErrorMessage = "Enter a valid email address.")]
public string Email { get; set; } = string.Empty;
```

> These are data annotations placed above the properties. `[Required]` rejects empty input, `[Range(1, 4)]` only accepts year levels from 1 to 4, and `[EmailAddress]` checks the email format. The `ErrorMessage` is the text shown to the user when a rule fails. `[Display]` only changes the label shown on the form, for example "Full Name" instead of "FullName".

---

### 3. `StudentStore` (Services/StudentStore.cs)

```csharp
public class StudentStore
{
    private readonly List<Student> _students = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public IReadOnlyList<Student> GetAll()
    {
        lock (_lock) return _students.ToList();
    }

    public void Add(Student student)
    {
        lock (_lock)
        {
            student.StudentId = _nextId++;
            _students.Add(student);
        }
    }
}
```

> This class is the in-memory storage of the app. `_students` is the list that holds the records, so nothing is saved to a file or database. `Add` gives the student the next ID using `_nextId++`, then adds them to the list. `GetAll` returns a copy of the list. The `lock` makes sure two requests cannot change the list at the same time.

---

### 4. `Program.cs`

```csharp
builder.Services.AddSingleton<StudentManagementSystem.Services.StudentStore>();
```

> `AddSingleton` creates only one `StudentStore` and reuses it for every request. This is what keeps the records for as long as the app runs. If a new store were created for each request, the list would be empty every time the page loads.

```csharp
pattern: "{controller=Student}/{action=Index}/{id?}"
```

> This is the default route. It makes the app open on the `Index` action of `StudentController`, so the first page is the list of students.

---

### 5. `StudentController` and `Index`

```csharp
private readonly StudentStore _store;

public StudentController(StudentStore store) => _store = store;

public IActionResult Index() => View(_store.GetAll());
```

> The controller receives the `StudentStore` through its constructor. This is called dependency injection, and ASP.NET Core provides the singleton registered in `Program.cs`. `Index` gets all the students from the store and passes them to the Index view.

---

### 6. `Create` (GET)

```csharp
[HttpGet]
public IActionResult Create() => View();
```

> This action runs when the user opens the registration page. It only returns the empty form.

---

### 7. `Create` (POST)

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create(Student student)
{
    if (!ModelState.IsValid)
        return View(student);

    _store.Add(student);
    return RedirectToAction(nameof(Index));
}
```

> This action runs when the form is submitted. ASP.NET Core fills a `Student` object from the form fields, then checks it against the validation attributes. `ModelState.IsValid` is `false` if any rule fails, so the form is shown again with the user's input and the error messages, and nothing is saved. If everything is valid, the student is added to the store and `RedirectToAction` sends the user to the Index page. `[ValidateAntiForgeryToken]` protects the form from forged requests.

---

### 8. `Create.cshtml`

```html
<form asp-action="Create" method="post" novalidate>
    <div class="mb-3">
        <label asp-for="Email" class="form-label"></label>
        <input asp-for="Email" class="form-control" />
        <span asp-validation-for="Email" class="text-danger"></span>
    </div>
    ...
    <button type="submit" class="btn btn-primary">Register</button>
</form>
```

> This is the registration form. `asp-for` connects each label and input to a property of the model, and `asp-validation-for` shows the error message for that property when validation fails. `asp-action="Create"` with `method="post"` sends the form to the POST action. `novalidate` turns off the browser's own pop-ups, so the messages from the model are the ones that appear. The block above shows only the Email field, and the other three fields follow the same pattern.

---

### 9. `Index.cshtml`

```html
@if (!Model.Any())
{
    <p>No students registered yet.</p>
}
else
{
    <table class="table table-striped">
        ...
        @foreach (var s in Model)
        {
            <tr>
                <td>@s.StudentId</td>
                <td>@s.FullName</td>
                <td>@s.Course</td>
                <td>@s.YearLevel</td>
                <td>@s.Email</td>
            </tr>
        }
    </table>
}
```

> This view receives the list of students from the controller. If the list is empty, it shows a message. Otherwise, the `foreach` loop creates one table row for each student, and `@` inserts the value of each property into the row.

---

### 10. Application flow

> 1. The app opens on `Index`, which shows the table of students.
> 2. The user clicks **Register New Student**, and the GET `Create` action shows the form.
> 3. The user submits the form, and the POST `Create` action receives a `Student` object.
> 4. The validation attributes are checked using `ModelState.IsValid`.
> 5. If invalid, the form is returned with error messages. If valid, the student is saved in `StudentStore` and the user is redirected to `Index`.

---

## Testing Evidence

### Test Case 1: Register a valid student

| Input | Expected Result | Actual Result |
|---|---|---|
| Full Name: Yuan Dominique Biong, Course: BSCS, Year Level: 2, Email: yuandominiquetbiong@iskolarngbayan.pup.edu.ph | Redirects to the Index page and the record appears in the table.


### Test Case 2: Submit an invalid email address

| Input | Expected Result | Actual Result |
|---|---|---|
| Full Name: Juan Dela Cruz, Course: BSIT, Year Level: 4, Email: invalidemailaddress.com | Stays on the form and shows "Enter a valid email address." No record is added.


### Test Case 3: Submit Year Level 5

| Input | Expected Result | Actual Result |
|---|---|---|
| Full Name: Juan Dela Cruz, Course: BSIT, Year Level: 5, Email: JuanDelaCruz@gmail.com| Stays on the form and shows "Year level must be between 1 and 4." No record is added.
