# Municipal Services MVC App

Demo video: https://youtu.be/ubjgfxtWSTs


# Use of AI in Development

AI tools were used only for design assistance, specifically for improving CSS styling and JavaScript (Intro.js integration) to enhance the user interface and user experience. 
All logic, structure, and functionality of the application were developed manually.
This is a simple ASP.NET Core MVC web application built for academic purposes. The app helps municipalities streamline citizen engagement by allowing users to report local issues, while placeholders are prepared for events and service request tracking.  


## Features
- **Report Issues**: Citizens can submit an issue with:
  - Title  
  - Description  
  - Location  
  - Category  
  - Optional attachments (images/documents)  
- **Interactive Walkthrough**: Uses Intro.js to guide new users through the interface.  
- **Future Expansion**: Sections for events and service request tracking are included but currently disabled.  


## Requirements
- [.NET 9 SDK](https://dotnet.microsoft.com/download) or later  
- Visual Studio / Visual Studio Code  
- A modern web browser  


## How to Compile
1. Clone the repository:
   ```bash
   git clone https://github.com/ST10263888-Nandi-Msimanga/Prog7312_POE.git
   cd Prog7312_POE

	2.	Restore dependencies:

dotnet restore


	3.	Build the project:

dotnet build


How to Run
	1.	From the project root, run:

dotnet run --project MunicipalApp


	2.	The app will start on https://localhost:5001 (or another port if configured).
	3.	Open the link in your browser.


# How to Use
	•	Report an Issue
	•	Click Report Issues on the home page.
	•	Fill in the form with issue details, location, and category.
	•	Optionally attach an image or document.
	•	Submit the form to log the issue.
	•	Interactive Tour
	•	Click Start Tour to see a step-by-step walkthrough of the main features.
	•	Events & Status
	•	Currently disabled. These sections are prepared for future expansion.



