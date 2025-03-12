# 2025winter_Csharp_Project

## Description

Our application will be a scheduling platform for exams at Dawson to be used by students and teachers.

It will allow students to login using their username and password and choose their program, it will then allow them to see all the test/exams midterms they have, which teachers will be able to schedule. As for the final exam, it will take it from the pdf that the college posts online and store it in the database. Students can then see and maybe be notified about the exam and what time it will start and end.

## FAQ

#### Sungeun:

- If an event requires multiple resources, should the system check resource availability before confirming the booking?
- Can events be edited after they are created? If so, should the client and staff be notified of changes automatically, so they can do something on it? For example, rescheduling the event.

#### Sabrina:

- Can you have multiple events at the same time?
- How exactly does purchasing resources work? Do we need to implement a monetary system?

#### Zoi:

- Is the system restricted to one account per username or can clients use the same username for multiple roles? Can user be both staff and client with the same username?
- How should the application handle scheduling conflicts? Does it prevent the user from scheduling when there’s an overlap?

## Teamwork Agreement

**What will you do to ensure your code is readable? For example, will you share your code frequently with your partners?**

We will ensure to write comments explaining our code. We will also give descriptive variable, method, class names. We will also avoid using magic numbers and will use constants/final whenever necessary.

**What procedure will you put in place to ensure committed code is functional?**

We will write a unit test to make sure that it is working. We will also ensure that the program can run / compile before commiting.

**How do you plan to test your code?**

Create unit tests for every public method, as well as for any scenarios that might cause exceptions. We might use mocking for extra testing.

**How do you plan to divide the work?**

We will discuss it before to make sure everyone has something to work on. We will ensure that classes/methods are evenly distributed.

**How will you ensure that your application is robust and does not fail due to user errors?**

We will handle exceptions so that the application does not crash, but rather gives a message to the user. We will create methods to validate user input.

For example, incorrect login credentials error, we are going to return invalid credentials without exposing the user’s security details.

**How will you ensure you have stand alone classes can be tested?**

The authentication logic is separate from exam scheduling logic.
Interfaces will be used for exam schedule, authentication, notifications (maybe) to allow flexibility and unit testing.
Each service will be independent. For example, ExamScheduler, NotiService, etc.

**Are there any other guidelines or expectations that you would like to ask of one another?**

Not that we can think of.

## Extra Features

- Getting the final exam schedule from dawson as a pdf and storing it in our database
- Sending notifications/reminders to user about their exams
- Warning users if two exams overlap in their schedule.
  - This will automatically check exam times for conflict when a student/teacher adds a new exam. If this conflict is raised, the system/program alerts the user and make them reschedule the exam.
- Get possible previous exams online related to the course if they are available as a link or possibly as pdfs
- Implement calendar – for this, we can use API

## Explanation of Each Class

### User Feature

#### IUserOperations

- Defines common user operations: authentication, updating profile. Implemented by Student and Teacher

#### PasswordAuthenticator

- Handles password security: hashing & validation.

#### Student

- Inherits from User, adds program enrollment.

#### Teacher

- Inherits from User, adds working hours management.

#### User

- Abstract base class for Student and Teacher, provides profile management operations.

#### UserDatabaseManager

- Stores and retrieves user data in the database, supports registration and authentication.

### Exam Feature

#### Exam

- Represents an exam event: course, time, instructor, location, registered students.

#### ExamManager

- Handles exam creation, updates, and deletion.

#### ExamScheduler

- manages the scheduling of exams and prevents conflicts.

#### ExamDBManager

- Manages database operations related to exams.

#### ExamImporter

Extracts exam schedule data from file and saves it into the system.

### Resource Feature

#### Resource

- represents a resource used in the exam system. ex. classroom, desk, etc.

#### ResourceManager

- Manages allocating & releasing resources for exams.

#### ResourceDBManager

Stores and retrieves resource availability in the database, and Manages database operations related to resource storage and allocation

### Notification Feature

#### Notification

- Sends exam reminders and alerts users of conflicting exams

#### NotificationDBManager

- Manages Database operations related to notifications ex.Stores and retrieves pending notifications from the database.
