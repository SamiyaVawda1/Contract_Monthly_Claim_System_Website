Project/Application name:
CMCS_PartOne
Current version 3.0
---------------------------------------------------------------------------
Description:
CMCS_PartOne is an MVC web application that offers Independent Contract Lecturers to submit claims monthly, Programme Coordinators to review or reject those claims and Academic Managers to approve or reject claims that have been reviewed by Programme Coordinators, all of this is done within a seamless user experience, making it easy for lecturers, coordinators and managers to carry out their tasks. 

The application does the following:
1) Lecturers can submit claims every month. 
2) Lecturers can view their claim information as well as their claim status. 
3. Lecturers can view their claim history.
4) Programme Coordinators can view all lecturer claims and either review or reject them. 
5) Programme Coordinators can view the claim status of all claims made by lecturers. 
6) Programme Coordinators can contact any lecturer if they have a concern or query. 
4) Academic Managers can view all lecturer claims that have been reviewed and either approve or reject them. 
5) Academic Managers can view the claim status of all claims made by lecturers. 
6) Academic Managers can contact any programme coordinator if they have a concern or query. 
8) Exit application
---------------------------------------------------------------------------
Software version:
Microsoft Visual Studio Community 2022 (64-bit) - Preview
Version 17.12.0 Preview 3.0
---------------------------------------------------------------------------
Hardware specs:
1.5 GHz or faster processor.
2GB to 8GB of RAM recommended.
1GB of available hard disk space.
Install Microsoft Visual Studio Community 2022 on a Solid State Drive(SSD) for better performance.
---------------------------------------------------------------------------
Software specs
Windows 10 version 1703 or higher: Home, Professional, Education, and Enterprise (LTSC and S are not supported).
Windows 11 version 21H2 or higher: Home, Pro, Pro Education, Pro for Workstations, Enterprise, and Education.
---------------------------------------------------------------------------
Installation Instructions:
Microsoft Visual Studio 2022 is required
Microsoft Visual Studio Community 2022 (64-bit) - Preview 
Version 17.10.0 Preview 1.0
---------------------------------------------------------------------------
How to run the program:
Click on the sln file to open the entire project then once the project is open, click on 'Start' towards the upper center of visual studio.
---------------------------------------------------------------------------
Welcome/Splash Page: 

There will be a welcome page informing you about what the Contract Monthly Claim System is, how it works and how different users can utilize the website. You can either click "Get started" to create a new account or "Log into an existing account" to log into an existing account. If this is the first time you are using the application, I recommend clicking "Get started". 

You will be met with another page that allows you to register as three different roles, IC (Independent Contract) Lecturer, Programme Coordinator and Academic Manager. You need to click on the role you wish to be. Then fill in your details and click "Register" there will be a confirmation page that informs you that an Admin will confirm your role shortly. Once the admin confirms your role, you can login with the details you entered on the registration page and you will be taken to your respective home page. 

If you have selected "Log into an existing account", fill in your email and corresponding password and you will be taken to your respective home page. 

---------------------------------------------------------------------------
Steps to use the application:
Once you are on the home page, you can follow these steps to use the application:

- IC Lecturer 
1). Submit a claim
2). View Claim Status 
3). View Claim History 

- Programme Coordinator 
1). Review Claims 
2). View Claim Status 
3). Contact 

- Academic Manager 
1). Approve Claims 
2). View Claim Status 
3). Contact

---------------------------------------------------------------------------

- IC Lecturer 

---------------------------------------------------------------------------

1) Submit a claim 
This page is where you will submit any claims you have. You will need to enter details such as your Lecturer ID, First Name, Last Name, Claims period start date, Claims period end date, Hours worked, Rate per hour, description of work and supporting documents. 

Note: 
Your claim period start and end date cannot exceed 31 days as it is a contract monthly claim system, your hours worked cannot exceed 744 (as there are 744 hours in one month) and your rate per hour cannot exceed 10000. Any invalid information entered or if no information is entered, will result in error messages on the form or  notifications explaining the error. And your claim will not be saved and submitted.
---------------------------------------------------------------------------
2) Claim Status
This page will display all the claims you have made such as the information you entered and the claim status. The claim status is tracked in real-time and you will see updates upon login in the form of notifications if either a programme coordinator or academic manager approves, reviews or rejects your claim. 

Note: You cannot see other lecturer's claims, only your own. Your claim status is updated in real-time. 
---------------------------------------------------------------------------
3) Claim History
This page will display all the claims you have made thus regardless of their status. It shows the history of all your claims and the status is updated in real-time as well. 

Note: You cannot see other lecturer's claim history, only your own. Your claim status is updated in real-time. 
---------------------------------------------------------------------------

- Programme Coordinator

---------------------------------------------------------------------------
1) Review Claims
This page will display all claims made by IC lecturers, it will display the information of the claims as well as their status. There are two buttons next to each claim that say "Review" and "Reject". All claims will have a status of "Pending" because you need to review the claims and decide whether you want to "Review" or "Reject" the claim. By clicking "Review" the status of the claim changes to Reviewed and disappears. By clicking "Reject" the status of the claim changes to "Rejected" and disappears. 
---------------------------------------------------------------------------
2) Claim Status
This page will display all the claims made by IC Lecturers, the information as well as their claim status. There are no buttons on this page as it is just for you to view the status of claims and keep track of lecturer claims. 
---------------------------------------------------------------------------
3) Contact
This page will display a form for you to enter details such as First Name, Last Name, the email of the IC lecturer you wish to contact and a description of the concern or query you have. After filling in all the details correctly, you can click the "Send" button and it will email the IC lecturer you have chosen. 

Note: If invalid information is entered into the form, your concern or query will not be emailed to the lecturer. If no information is entered, error messages will pop up accordingly. If you have successfully entered information and sent the email, a notification should pop up to tell you it is successful. 
---------------------------------------------------------------------------

- Academic Manager 

---------------------------------------------------------------------------

1) Approve claims
This page will display all claims made by IC lecturers that have been reviewed, it will display the information of the claims as well as their status. There are two buttons next to each claim that say "Approve" and "Reject". All claims will have a status of "Reviewed" because the programme coordinators have reviewed the "Pending  claims and your job is to approve or reject them. By clicking "Approve" the status of the claim changes to Approved and will disappear. By clicking "Reject" the status of the claim changes to "Rejected" and disappears. 

Note: You need to carefully review all information of the claim before approving or rejecting it. However, most of the time the claim will be valid because before claims are submitted by lecturers, the claims are checked against policies to ensure correct data is entered. You only need to carefully analyse the validity of the information, not the data.

---------------------------------------------------------------------------

2) Claim Status 
This page will display all the claims made by IC Lecturers, the information as well as their claim status. There are no buttons on this page as it is just for you to view the status of claims and keep track of lecturer claims. 

---------------------------------------------------------------------------

3) Contact
This page will display a form for you to enter details such as First Name, Last Name, the email of the Programme Coordinator you wish to contact and a description of the concern or query you have. After filling in all the details correctly, you can click the "Send" button and it will email the Programme Coordinator you have chosen. 

Note: If invalid information is entered into the form, your concern or query will not be emailed to the Coordinator. If no information is entered, error messages will pop up accordingly. If you have successfully entered information and sent the email, a notification should pop up to tell you it is successful. 
---------------------------------------------------------------------------


FAQs
1) Question:
Can data be kept after the website is closed?
   Answer:
Yes, your login details will be saved even after you exit the website. 

2) Question:
Are there any limitations to the amount of claims I can submit?
   Answer:
No, you can submit an unlimited amount of claims. However, it is not guaranteed that all of those claims will be reviewed and approved as valid supporting documents are required and usually Lecturers make one claim per month.

3) Question: 
Can I have more than one account?
    Answer: 
Yes you can. 

3) Question: 
Are there any other roles I can sign up as besides Lecturer, Coordinator and Manager?
    Answer: 
At the moment no, but there will be future development to allow this. 

3) Question: 
How do I use CMCS?
    Answer: 
You can use CMCS by opening it on your web browser and either clicking "Get Started" or "Log into an existing account".
---------------------------------------------------------------------------
Code acknowledgements

 Jaye Hannah
-> 9 of The Best UI Design Examples in 2024
-> To make the UI of my website more user friendly and visually appealing
-> Link: https://careerfoundry.com/en/blog/ui-design/inspirational-ui-design-examples/

---------------------------------------------------------------------------
Frameworks and plugins used:
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
    <startup> 
        <supportedRuntime version="v4.7.2" sku=".NETFramework,Version=v4.8.09032" />
    </startup>
</configuration>
---------------------------------------------------------------------------
Author info
Name: Samiya Vawda 
Email: ST10261605@vcconnect.edu.za 
---------------------------------------------------------------------------
What I have changed based on my lecturer's feedback: 

1. Default admin credentials not provided: I had not provided default admin credentials in my word document, rather only in my GitHub readme which could have been confusing and harder to find. So, I have added the default admin login credentials at the top of my word document to ensure my lecturer can easily find the admins default login credentials and to prevent any confusion. 

2. Files only had 2 fields: I have created a new file model with more properties, such as FileName, Data, Length and contentType. So, any document that is uploaded will have the above property information.

3. Display for document uploads: I have added a separate view for admins to view all documents that have been uploaded by lecturers, for ease of access and they can download any document to view. The document will automatically be downloaded as a PDF (as I have used a built-in library called iTextSharp) and sent to their downloads.  

---------------------------------------------------------------------------
Github Repository link:
https://github.com/VCWVL/prog6212-poe-ST10261605.git
