Markdown
# WNC-Order-Manager

Automated console application for parsing, structuring, and processing e-commerce orders from raw WNC mail files. 

## 🚀 Features
- **WNC Parsing:** Automatically scans local directories, processes incoming WNC files, handles internal HTML tags, and cleans customer info.
- **Excel Generation:** Exports processed data into a structured Excel format (`.xlsx`) using advanced cell styling and auto-adjusting contents.
- **Automated Emailing:** Sends customized SMTP confirmation emails to clients with dynamic content (based on current time/day).
- **Security & Optimization:** Refactored architecture using SOLID principles (SRP), featuring strict separation of concerns into distinct service managers.

## 🛠️ Technologies & Libraries Used
- **C# / .NET Core**
- **ClosedXML** (for Excel reporting)
- **MailKit & MimeKit** (for secure SMTP emailing)