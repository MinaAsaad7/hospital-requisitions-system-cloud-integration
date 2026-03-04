Hospital Requisition System (Cloud Integrated)

A C# WinForms desktop application for managing hospital requisitions, integrated with Microsoft Azure cloud services.

Overview

+ This system allows hospital staff to:

+ Search and view inventory items

+ Create and manage requisitions

+ Upload item images to Azure Blob Storage

+ Retrieve images dynamically from cloud storage

+ Store structured data securely in Azure SQL Database

+ This project demonstrates real-world cloud integration within a desktop application environment.

Architecture
+ Desktop Application

+ C# WinForms (.NET Framework)

+ Cloud Services

+ Azure SQL Database

+ Azure Blob Storage (Image Upload + Public Read Access)

+ Data Access

+ ADO.NET

+ ConfigurationManager (secure configuration handling)

Cloud Integration
  
+ Azure SQL
  
+ Stores inventory and requisition data

+ Secure connection using connection strings

+ Structured relational database design

+ Azure Blob Storage

+ Handles image upload functionality (button is hidden by default)

+ Stores item images in cloud container

+ Uses secure connection string for uploads

+ Public read-only access for image display

+ Cloud services are hosted on Microsoft Azure.

Image URL Configuration

+ Images are retrieved using a dynamically constructed public Blob URL.

+ The image link is built from two configuration values stored in App.config:

+ BlobBaseUrlStart

+ BlobBaseUrlEnd

+ Example:

+ BlobBaseUrlStart
https://youraccount.blob.core.windows.net/images/

+ BlobBaseUrlEnd
.jpg

+ The final image URL is constructed dynamically:

Final URL = BlobBaseUrlStart + ImageName + BlobBaseUrlEnd

This approach allows:

+ No hardcoded URLs in source code

+ Easy environment changes

+ Cleaner architecture

+ Safer configuration management

Security Practices

+ Sensitive configuration values are stored in App.config, which is excluded from version control.

+ The repository includes:

+ App.config.example

+ This file provides a template for required configuration values without exposing secrets.

+ Build folders (bin/, obj/) are excluded from version control to prevent accidental credential exposure.

Setup Instructions

+ Clone the repository

+ Copy App.config.example

+ Rename it to App.config

+ Add your:

+ Azure SQL connection string

+ Azure Blob Storage connection string

+ Build and run using Visual Studio

Technologies Used

+ C#

+ .NET Framework

+ WinForms

+ ADO.NET

+ Azure SQL Database

+ Azure Blob Storage

+ Git

Purpose of This Project

This project demonstrates:

+ Cloud integration within desktop applications

+ Secure configuration management

+ Azure service implementation

+ Clean separation of concerns

Author
Mina Asaad
