Authors: 
- Zackary Hart
- Tyler Terra
- Jackson Oravetz
- Nathan Spence

Class: Spring, EECS3550:805 Software Engineering
Date: 2/9/26 to 4/16/26
## Overview
The name of the project is Resume#. The goal of the project is to provide an all-in-one place for job searching. Behind the scenes, there will be resume processing that uses machine learning to find jobs that best fit your qualifications. The project will be read in a provided resume to gather user qualifications. It will use job site APIs and those qualifications to find relevant jobs for the user. It may eventually include functionality to craft a custom resume tailored to each discovered job. All resumes and job applications will be tracked in a database.

## Setup and Installation Instructions
---
##### 0. Prerequisites:
- 15 GB
- Windows
- Python 3.11
-  Visual Studio Community 2022/2026


Install Visual Studio Community workloads:
- ASP.NET and web development
- Python development
- .NET 8.0 Runtime
##### 1. Configure startup projects in Visual Studio:
- Open ResumeSharp.SLN file 
- Click drop down ResumeSharp.Client
	- Click Configure Startup Projects to go to Solutions 'ResumeSharp' Project Pages
	- Under Common Properties - 'Configure Startup Projects'
		- Select 'Multiple startup projects'
		- Under 'Project' tap : set [Action] to 'Start' for .Client and .Logic
		- Click Apply and Yes on the pop up, close window

##### 2. Install python dependencies:
- Navigate and right-click `ResumeSharp.Logic` to open in terminal
- Run: `pip install -r requirements.txt` or `python -m pip install -r requirements.txt` in terminal
- Install Model: Run `python -m spacy download en_core_web_trf`

##### 3. API Keys Setup
appsettings.json is not tracked by Git. After pulling, create a file called appsettings.json in ResumeSharp.Logic by copying appsettings.example.json and filling in your own API keys for Adzuna, JSearch, and Jooble.

Copy and paste this into your appsettings.json:
{
  "ApiKeys": {
    "Adzuna": {
      "AppId": "7ecdcc68",
      "AppKey": "fb1c08541226840ec794090c7d7f37bb"
    },
    "JSearch": {
      "ApiKey": "413ec9147cmshb4884c24924f2c4p152c6bjsne198984fa53e"
    },
    "Jooble": {
      "ApiKey": "7fc94218-e1f8-4c76-b91a-0cca8f192024"
    }
  }
}
##### 4. Run Project:
- Click Start
- Pop ups click Yes for all
- Under Manage Resume - 'Upload Resume' - 'Choose File', upload a file
	- Will detect a skills section if not manually input skills under Parsed Skills
- Press "SAVE TO DB"
- Can go to Search Jobs
	- Add desired skills to the API search by clicking skills and press "Search Jobs"
	- Jobs found will appear under Results with total jobs found
	- Can press track jobs and will appear under Track Jobs
	
## Useful or Source Links
- https://blazor.radzen.com/
- https://spacy.io/
- https://sbert.net/
- https://github.com/