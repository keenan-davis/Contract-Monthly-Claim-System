# PROG6212 POE - Contract Monthly Claim System (CMCS)
# Table Of Contents
 [Video](#video)
 
 [Documentation](#documentation)
 
 [Project Plan](#project-plan)
 
 [GUI Link](#gui-link)
# Video 🎥
[ST10201316 - PROG6212 POE](https://www.youtube.com/watch?v=HNp_0tszpUk)
# Documentation
## Documentation on the GUI
### Design choices on the GUI
1. Color Scheme
   - Dominant Color: The bold, saturated blue color creates a sense of trust and reliability, often associated with corporate entities. It also provides a strong contrast for the white text, ensuring readability.
   - White Text: The white text on the blue background offers excellent contrast and is easy to read. It also maintains a consistent look and feel throughout the interface.
2. Layout
   - Centered Alignment: The elements are centered vertically and horizontally, creating a balanced and visually appealing structure of the website. This also helps to draw the user's eye directly to the login form.
   - Clear Separation: The different sections (header, login form, and footer) are separated by appropriate spacing, making the interface easy to navigate and understand.
3. Navigation
   - Minimalist Approach: The navigation is kept simple with only two options: **Login** and **Register.** This avoids overwhelming the user with too many choices.
   - Clear Placement: It is standard practice for web interfaces to arrange the navigation elements in the upper right corner.
4. Form Design
   - Label Placement: The labels are placed above the corresponding input fields, which is a standard and intuitive layout.
   - Input Field Design: The input fields have a clear, uncluttered design, making it easy for users to enter their information.
   - Placeholder Text: The placeholder text within the input fields provides helpful hints to the user, reducing the need for additional instructions.

     
   
![Login Page](https://github.com/user-attachments/assets/f56d85f9-2f1a-4054-b747-4a281cc4fa76)
![Register Page](https://github.com/user-attachments/assets/bed72473-4abb-4ebd-b582-3c2d2f7c9f4b)
5. Footer
   
   - **Don't have an account? Sign up/  Have an account? Login here**.

      link: This link provides a clear path for new users to create an account/ login to their existing account, encouraging them to continue with the registration process/ login to see their claim status.
![Home Page](https://github.com/user-attachments/assets/86149671-e7a3-40b5-bdae-542e994b82da)
![Claims Submission Page (Lecturers)](https://github.com/user-attachments/assets/4465a943-9877-423e-a2e8-4b5d2445d9f9)
6. Content
   - Personalized Greeting: "Welcome John" adds a personal touch and gives the user a sense of value and acknowledgement.
   - Clear Explanation: The text below the greeting provides a clear explanation of the page's purpose, helping the user understand the context.
   - Call to Action: The **Claims** button acts as a clear call to action, guiding the user to the next step in the process.
   - Prominent Button: The **Submit Claim** button is prominently placed at the bottom of the form, making it easy for the user to find and activate.
![Claims Status Page](https://github.com/user-attachments/assets/b4d4fafc-e333-423f-921d-a3707c768bbf)

7. Feedback
   - Clear Status Message: The "Your claim is approved" message provides immediate feedback to the user, confirming the successful submission of the claim.
![management claim](https://github.com/user-attachments/assets/3f7e5a45-dbab-489a-86e2-ee4f069e6c62)

8. Noticable Buttons
   - The "Accept Claim" and "Reject Claim" buttons are prominently placed below the form, making it easy for the user to find and activate.
![Claim History](https://github.com/user-attachments/assets/c35d2913-7f73-4281-a43f-ae38bc5996cb)
9. Form Design (Claim History)
    - Date Picker: The date picker format (DD/MM/YYYY) is commonly used in many regions, making it familiar to users.
    - Call to Action: The **Add New Claim** button is prominently placed below the form, making it easy for the user to find and activate
## Documentation on the Database 
A user-friendly web front end and a C#.NET backend comprises the client-server architecture of the system. 
The links between the main components—User, Lecturer,  Management, Claim, Claim Item, Supporting Document, and Approval—are represented in the UML class diagram.

![Databases drawio (1)](https://github.com/user-attachments/assets/167c9b46-fd04-445e-b2a4-8e2a603de2d8)


- 	User Class: A base class for all users, including Lecturers, Coordinators, and Managers, containing essential attributes like userID, username, and role.
-	Lecturer Class: Inherits from User and has specific attributes like hourlyRate. Lecturers can submit claims.
-	Management Class: Inherit from User, providing methods to approve or reject claims.
-	Claim Class: Represents each claim submission with attributes like totalAmount and status.
-	ClaimItem Class: Tracks individual hours worked and corresponding rates for each claim.
-	SupportingDocument Class: Represents files uploaded by lecturers to support their claims.
-	Approval Class: Records the approval status and who authorized the claim.
Relationships:
- User is a base class for Lecturer, ProgrammeCoordinator, and AcademicManager.
- A Lecturer submits multiple Claims (one-to-many relationship).
- Each Claim can contain multiple ClaimItems (one-to-many relationship).
- Each Claim can also have multiple SupportingDocuments (one-to-many relationship).
- Management can approve or reject a Claim (association with Approval).

# Project Plan
![Project Plan](https://github.com/user-attachments/assets/3ec67fad-61db-4538-9dd1-9ce723427a1e)

## Phase 1: Planning (1 week)
### Task 1: Requirements Gathering (3 days)
-	Meet with stakeholders (lecturers, managers) to understand detailed requirements.
-	Document system functionalities (login, claim submission, approval workflow, etc.).
-	Deliverable: Requirements Specification Document.


### Task 2: Project Setup (2 days)
   - Set up project management tools.
   - Deliverable: Project management setup.
## Phase 2: Design (1.5 Weeks)
### Task 3: System Architecture Design (3 days)
-	Define the system’s overall architecture, including database schema, class diagram (UML), and application layers.
-	Deliverable: Architectural Diagrams, Database Schema.
### Task 4: User Interface (UI) Design (3 days)
-	Create wireframes/mock-ups for the main screens (login, dashboard, claim submission, approval forms).
-	Design user flows based on user roles (Lecturer, Coordinator, Manager).
-	Deliverable: UI Wireframes, Design Prototypes.
### Task 5: Database Design (2 days)
- Design the database tables for the system based on the UML diagram (Lecturers, Claims, Approvals, etc.).
- Deliverable: ER Diagram, Database Schema SQL Scripts.
## Phase 3: Development (3 Weeks)
### Task 6: Backend Development (1.5 Weeks)
- Subtask 6.1: Set up .NET Core Framework (1 day)
- Subtask 6.2: Develop User Authentication System (Login/Registration, Roles) (3 days)
- Subtask 6.3: Implement Claim Submission Feature (claim form, calculations) (4 days)
- Subtask 6.4: Develop Claim Review and Approval Workflow (3 days)
- Deliverable: Functional backend system with working APIs for claim management and approval workflows.
### Task 7: Frontend Development (1.5 Weeks)
- Subtask 7.1: Implement UI for Login/Registration (2 days)
- Subtask 7.2: Develop Lecturer Dashboard and Claim Submission Pages (4 days)
- Subtask 7.3: Develop Coordinator/Manager Approval Pages (4 days)
- Deliverable: Functional frontend interface connected to the backend.
### Task 8: Integrating Backend and Frontend (3 days)
- Connect the backend APIs to the frontend user interface.
- Ensure proper data flow between UI and database.
- 	Deliverable: Integrated web application.
## Phase 4: Testing (1 Week)
### Task 9: Unit Testing (3 days)
- Write unit tests for backend APIs (authentication, claims, approvals).
- Test calculations for claim submission and approval workflows.
- Deliverable: Unit Test Results.

### Task 10: Bug Fixes and Optimization (1 day)
- Fix any identified bugs from testing.
- Optimize performance, UI/UX, and database queries.
- Deliverable: Bug-free, optimized system.
## Phase 5: Deployment (0.5 Week)
### Task 11: Final Deployment Setup (2 days)
- Set up a cloud hosting platform (Azure) for deployment.
- Deploy the prototype to a staging environment.
- Deliverable: CMCS prototype live in staging.
### Task 12: Documentation (2 days)
- Prepare technical documentation (system architecture, database design).
- Write user manuals for lecturers, coordinators, and managers.
- Deliverable: Complete project documentation.
# GUI Link
[https://www.figma.com/design/cv0CXT6BwClPCmgqZXuU7F/PROG6212?node-id=20-38&node-type=frame&t=ygUMCXxs3EMkY09X-0](https://www.figma.com/design/cv0CXT6BwClPCmgqZXuU7F/PROG6212?node-id=20-38&node-type=frame&t=ygUMCXxs3EMkY09X-0)
