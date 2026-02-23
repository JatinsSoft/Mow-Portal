using System.ComponentModel;

namespace MealsOnWheels.SPA.CommonHelper
{
    public static class CommonEnums
    {
        public enum Operation
        {
            Create = 1,
            Edit = 2,
            Update = 3,
            Reset = 4,
            Cancel = 5,
            Back = 6,
            Add = 7,
            Submit = 8,
            Assign = 9,
            View = 15,
            [Description("Close Workflow")]
            CloseAudit = 10,
            Upload = 11,
            [Description("Send to Auditee")]
            SendToAuditee = 12,
            [Description("Move to Control Effectiveness")]
            MoveToControlEffectiveness = 13,
            Remarks = 14,
        }

        public enum PageRouteTo
        {
            [Description("/logout")]
            Logout,
            [Description("/")]
            Login,
            [Description("/forgotpassword")]
            ForgetPassword,
            [Description("/resetpassword")]
            ResetPassword,
            [Description("/user")]
            User,
            [Description("/user/internal")]
            InternalUser,
            [Description("/user/view")]
            ViewUser,
            [Description("/user/addedit")]
            AddEditUser,
            [Description("/role")]
            Role,
            [Description("/role/view")]
            ViewRole,
            [Description("/role/addedit")]
            AddEditRole,
            [Description("/userverification")]
            UserVerification,
            [Description("/vendor")]
            Vendor,
            [Description("/industry")]
            Industry,
            [Description("/controls")]
            Controls,
            [Description("/createcontrol")]
            CreateControl,
            [Description("/createsubcontrol")]
            CreateSubControl,
            [Description("/viewcontrol")]
            Viewcontrol,
            [Description("/viewsubcontrol")]
            Viewsubcontrol,
            [Description("/templatelist")]
            TemplateList,
            [Description("/applications")]
            Applications,
            [Description("/createapplication")]
            CreateApplication,
            [Description("/viewapplication")]
            ViewApplication,
            [Description("/addmapping")]
            AddMapping,
            [Description("/viewtemplatecontrol")]
            ViewTemplateControl,
            [Description("/viewtemplatesubcontrol")]
            ViewTemplateSubControl,
            [Description("/edittemplate")]
            EditTemplate,
            [Description("/viewtemplate")]
            ViewTemplate,
            [Description("/createtemplate")]
            CreateTemplate,
            [Description("/createaudit")]
            CreateAudit,
            [Description("/audit")]
            Audit,
            [Description("/audittrail")]
            AuditTrail,
            [Description("/viewaudit")]
            ViewAudit,
            [Description("/viewauditcontrol")]
            ViewAuditControl,
            [Description("/viewauditsubcontrol")]
            ViewAuditSubControl,
            [Description("/addmorecontrols")]
            AddMoreControls,
            [Description("/escalationreminderslist")]
            EscalationList,
            [Description("/editescalation")]
            EditEscalation,
            [Description("/viewescalation")]
            ViewEscalation,
            [Description("/createescalation")]
            CreateEscalation,
            [Description("/updateauditcontrol")]
            UpdateAuditControl,
            [Description("/updateauditsubcontrol")]
            UpdateAuditSubControl,
            [Description("/controleffectiveness")]
            ControlEffectiveness,
            [Description("/processwalkthroughauditworkflow")]
            ProcessWalkthrough,
            [Description("/controlobservation")]
            ControlObservation,
            [Description("/controlevidenceauditworkflow")]
            ControlEvidence,
            [Description("/testresult")]
            TestResult,
            [Description("/auditreport")]
            Reports,
            [Description("/domain")]
            Domain,
            [Description("/exitreason")]
            ExitReasons,
            [Description("/addexitreason")]
            ModifyExitReasons,
            [Description("/kitchen")]
            Kitchen,
            [Description("/add-kitchen")]
            AddKitchen,
            [Description("/district")]
            Dhb,
            [Description("/add-district")]
            AddDhb,
            [Description("/edit-district")]
            EditDhb,
            [Description("/route")]
            Route,
            [Description("/add-route")]
            AddRoute,
            [Description("/add-mealtype")]
            AddMealType,
            [Description("/mealtype")]
            MealType,
            [Description("/driverAssociation")]
            DriverAssociation,
            [Description("/City")]
            City,
            [Description("/add-City")]
            AddCity,
            [Description("/add-driverAssociation")]
            AddDriverAssociation,
            [Description("/add-client")]
            AddClient,
            [Description("/client")]
            Client,
            [Description("/referrers")]
            Referrers,
            [Description("/mealprice")]
            Mealprice,
            [Description("/add-mealprice")]
            AddMealprice,
            [Description("/add-referrers")]
            AddReferrer,
            [Description("/specialinstruction")]
            SpecialInstruction,
            [Description("/add-specialinstruction")]
            AddSpecialInstruction,
            [Description("/ethnicity")]
            Ethnicity,
            [Description("/add-ethnicity")]
            AddEthnicity,
            [Description("/clientsequence")]
            ClientSequence,
            [Description("/dashboard")]
            Dashboard,
            [Description("/usermanagement")]
            UserManagement,
            [Description("/add-usermanagement")]
            AddUserManagement,
            [Description("/clientlist")]
            ClientListReport,
            [Description("/exception-report")]
            ExceptionReport,
            [Description("/labellist")]
            Label,
            [Description("/traylist")]
            TrayList,
            [Description("/driverlist")]
            DriverList,
            [Description("/driversassociationreport")]
            DriverListAssociation,
            [Description("/dhb")]
            DHB,
            [Description("/referral-form")]
            ReferralForm,
        }

        public enum FilterMessage
        {
            [Description("ToDate should not be less than FromDate.")]
            DateValidation,
            [Description("Start Date should be less than End Date.")]
            DateCheck,
            [Description("Type is required. Please select a report type.")]
            TypeValidation,
            [Description("Select Kitchen First")]
            KitchenValidation,

            [Description("Please select custom from date")]
            StartValidation,

            [Description("Please select custom end date")]
            EndValidation,

            [Description("Report downloaded successfully!")]
            Report,
            [Description("No records found for the selected criteria.")]
            NoReport,
            [Description("An error occurred while generating the report.")]
            ErrorReport,
            [Description("Maximum of 5 days can only be selected.")]
            DateRangeExceed,
            [Description("Start Date should be greater than or equal to")]
            CurrentDateValidation,
            [Description("Month should less than or equal")]
            MonthExceedValidation
        }
        public enum DateFormats
        {
            [Description("dd/MM/yyyy")]
            DateFormat,
            [Description("dd/MM/yyyy HH:mm:ss")]
            DateTimeFormat,
            [Description("dd/MM/yyyy HH:mm")]
            DateTimeFormatWithoutSeconds,
            [Description("dd/MM/yyyy HH:mm tt")]
            DateTimeFormat12Hour,
            [Description("dd/MM/yyyy HH:mm:ss tt")]
            DateTimeFormat12HourWithSeconds,
            [Description("MM/dd/yyyy")]
            UsDateFormat,
            [Description("dd MMMM yy")]
            DdMmmmyyFormat,
            [Description("dd MMM, yyyy")]
            DdMmmmyyyyFormat,
            [Description("yyyy-MM-dd")]
            YyyyMmDd,

        }

        public enum FileUpload
        {
            [Description("File size is more than 200 MB")]
            FileSizeError200Mb,
            [Description("File size is more than 100 MB")]
            FileSizeError100Mb,
            [Description("xlsx,xls")]
            AllowedExtensions,
            [Description("Only files format (.xlsx, .xls, .jpeg, .png, .txt, .doc, .docx, .pdf, .pptx, .msg) are supported")]
            PleaseUploadExcelFile,
            [Description("You may upload only one Excel file at a time. If you have multiple files, please upload them individually")]
            DoubleExcelRestriction,
            [Description("File uploaded successfully.")]
            SuccessFileUpload,
            [Description("Upload Error: One or more fields in your bulk upload Excel are incorrect. Please ensure all fields are correct data and try again.")]
            FailureAndReDownloadExcel,
            [Description("Upload Error: The fields in the uploaded Excel file do not match the required format. Please refer to the template for the correct format and try again.")]
            MismatchExcelColumn,
            [Description("Upload Error: One or more fields in your bulk upload Excel are blank. Please ensure all fields contain data and try again.")]
            BlankRowExcelFile,
            [Description("Error:The file upload failed due to an error. Please check the file and try again")]
            FailureUploadExcel,
            [Description("xlsx,xls,jpeg,png,txt,doc,docx,pdf,pptx,msg")]
            AllowedProcessWalkthroughExtensions,
            [Description("You may upload only 5 files.")]
            MaxFiveRestriction,
            [Description("xlsx,xls,jpeg,png,txt,doc,docx,pdf,pptx,msg,csv,ppt,jpg,zip")]
            AllowedControlObservationExtensions,
            [Description("Only files format (.xlsx, .xls, .jpeg, .png, .txt, .doc, .docx, .pdf, .pptx, .msg, .csv, .ppt, .jpg, .zip) are supported")]
            PleasUploadRtpFile,
            [Description("Please upload atleast one excel file")]
            PleaseUploadAnyExcelFile,
            [Description("You may upload only {MaxFiles} files.")]
            MaxRestrictionRTP,
            [Description("You may upload only {MaxFiles} files in a finding.")]
            TotalMaxRestrictionRTP,
            [Description("xlsx,xls,jpeg,png,jpg,txt,doc,docx,pdf,ppt,pptx,zip,csv,msg")]
            AllowedFileExtensionsForUploadControlEvidenceAuditWorkFlow,
            [Description("Only files format (.xlsx, .xls, .jpeg, .png, .jpg, .txt, .doc, .docx, .pdf, .pptx, .ppt, .msg, .csv, .zip) are supported.")]
            PleasUploadControlEvidenceAuditWorkFlowFile,
            [Description("You can upload only {MaxFiles} files in an audit.")]
            MaxFileRestrictionInAuditCreation,
            [Description("File already exists")]
            fileexists,
            [Description("You can only upload {MaxFiles} files in an evidence.")]
            EvidenceMaxFileUploadRestriction,
            [Description("You can only upload {MaxFiles} files in a walkthrough.")]
            WalkthroughMaxFileUploadRestriction,
            [Description("You can only upload {MaxFiles} files in a test result.")]
            TestResultMaxFileUploadRestriction,
            [Description("Please upload atleast one file")]
            UploadFileRTP,
            [Description("Only files format (.xlsx, .xls) are supported")]
            BulkUploadExcelFile,
            [Description("File {fileName} is not allowed. Please upload a valid file.")]
            InvalidFIleType,
            [Description("This sequence number already in use.")]
            SequnceUpdateDuplicate,
            [Description("Sequence number must be greater than 0..")]
            SequnceUpdateValue,
            [Description("Oracle ID already Exists!")]
            OracleIdExit,
        }
        public enum EscalationType
        {
            [Description("Escalation")]
            Escalation,
            [Description("Reminder")]
            Reminder
        }

        public enum Priority
        {
            [Description("Low")]
            Low = 1,
            [Description("Medium")]
            Medium = 2,
            [Description("High")]
            High = 3
        }

        public enum ControlEvidenceStatus
        {
            [Description("16,17,18,19,20,21")]
            AllowedStatusIdsForAuditor
        }

        public enum StatusType
        {
            [Description("Audit Created")]
            AuditCreated,
            [Description("Audit Initiated")]
            AuditInitiated,
            [Description("Audit Inprogress")]
            AuditInprogress,
            [Description("Audit Status")]
            AuditStatus,
            [Description("ControlEffectiveness")]
            ControlEffectiveness,
            [Description("ControlObservation")]
            ControlObservation,
            [Description("Active")]
            ActiveStatus,
            [Description("Inactive")]
            InActiveStatus,
            [Description("active")]
            SequenceActive,
            [Description("SequenceNo")]
            SequenceNumber,
            [Description("change")]
            Change,
            [Description("pause")]
            Pause,
            [Description("Change of Meal")]
            ChangeOfMeal,
            [Description("On-hold")]
            OnHold
        }

        public enum Status
        {
            [Description("created")]
            Created = 1,
            [Description("initiated")]
            Initiated = 2,
            [Description("in progress")]
            InProgress = 3,
            [Description("completed")]
            Completed = 4,
            [Description("effective")]
            Effective = 5,
            [Description("partially effective")]
            PartiallyEffective = 6,
            [Description("non-effective")]
            NonEffective = 7,
            [Description("opportunity for improvement")]
            OpportunityForImprovement = 8,
            [Description("walkthrough pending")]
            WalkthroughPending = 9,
            [Description("walkthrough inprogress")]
            WalkthroughInProgress = 10,
            [Description("walkthrough skipped")]
            WalkthroughSkipped = 11,
            [Description("walkthrough completed")]
            WalkthroughCompleted = 12,
            [Description("open")]
            Open = 13,
            [Description("closed")]
            Closed = 14,
            [Description("evidence requested")]
            EvidenceRequested = 15,
            [Description("evidence review pending")]
            EvidenceReviewPending = 16,
            [Description("evidence submitted")]
            EvidenceSubmitted = 17,
            [Description("evidences accepted")]
            EvidencesAccepted = 18,
            [Description("evidences rejected")]
            EvidencesRejected = 19,
            [Description("evidences clarification required")]
            EvidencesClarificationRequired = 20,
            [Description("evidences partially approved")]
            EvidencesPartiallyApproved = 21,
            [Description("accept")]
            Accept = 22,
            [Description("reject")]
            Reject = 23,
            [Description("clarification required")]
            ClarificationRequired = 24
        }

        public enum Roles
        {
            [Description("IRM Owner")]
            IRMealsOnWheelsner = 1,
            [Description("IRM Team Member")]
            IRMTeamMember = 2,
            [Description("Audit Manager")]
            AuditManager = 3,
            [Description("Audit Team Member")]
            AuditTeamMember = 4,
            [Description("Auditee Manager")]
            AuditeeManager = 5,
            [Description("Auditee Team Member")]
            AuditeeTeamMember = 6
        }

        public enum ExpendableType
        {
            [Description("Control")]
            Control = 1,
            [Description("SubControl")]
            SubControl = 2,
            [Description("TemplateControl")]
            TemplateControl = 3,
            [Description("TemplateSubControl")]
            TemplateSubControl = 4,
            [Description("AuditControl")]
            AuditControl = 5,
            [Description("AuditSubControl")]
            AuditSubControl = 6,
            [Description("AuditEvidence")]
            AuditEvidence = 7,
        }

        public enum PermissionEnums
        {
            [Description("View")]
            View = 1,
            [Description("Add")]
            Add = 2,
            [Description("Edit")]
            Edit = 3,
            [Description("Read")]
            Read = 4,
            [Description("ReadWrite")]
            ReadWrite = 5,
        }

        public enum ModuleSectionEnums
        {
            [Description("Dashboard")]
            Dashboard,
            [Description("audits")]
            Audits,
            [Description("role management")]
            RoleManagement,
            [Description("template management")]
            TemplateManagement,
            [Description("application management")]
            ApplicationManagement,
            [Description("vendor management")]
            VendorManagement,
            [Description("industry management")]
            IndustryManagement,
            [Description("control management")]
            ControlManagement,
            [Description("reports")]
            Reports,
            [Description("User Management")]
            UserManagement,
            [Description("audit trail")]
            AuditTrail,
            [Description("escalation and reminders")]
            EscalationAndReminders,
            [Description("nominate/ change irm team member(s)")]
            AssignIrmTeamMember,
            [Description("nominate/ change audit manager")]
            AssignAuditManager,
            [Description("nominate/ change audit team member(s)")]
            AssignAuditTeamMember,
            [Description("nominate/ change auditee - owner(s)")]
            AssignAuditeeManager,
            [Description("nominate/ change auditee team member(s)")]
            AssignAuditeeTeamMember,
            [Description("initiate control walkthrough")]
            InitiateControlWalkthrough,
            [Description("accept control walkthrough")]
            AcceptControlWalkthrough,
            [Description("request control evidence")]
            RequestControlEvidence,
            [Description("submit control evidence")]
            SubmitControlEvidence,
            [Description("accept/reject submitted evidence")]
            AcceptRejectSubmittedEvidence,
            [Description("control effectiveness")]
            ControlEffectiveness,
            [Description("test result")]
            TestResult,
            [Description("control observation - add finding")]
            ControlObservationAddFinding,
            [Description("control observation - submit finding")]
            ControlObservationSubmitFinding,
            [Description("audit workflow closure")]
            AuditWorkflowClosure,
            [Description("domain management")]
            DomainManagement,
            [Description("kitchen management")]
            KitchenManagement,
            [Description("exit reasons management")]
            ExitReasonsManagement,
            [Description("District management")]
            DhbManagement,
            [Description("driver management")]
            DriverManagement,
            [Description("meal type management")]
            MealTypeManagement,
            [Description("City management")]
            CityManagement,
            [Description("Route management")]
            RouteManagement,
            [Description("Special Instruction management")]
            SpecialInstructionManagement,
            [Description("meal price management")]
            MealPriceManagement,
            [Description("Ethnicity management")]
            EthnicityManagement,
            [Description("Referral management")]
            ReferralManagement,
            [Description("route management")]
            EditClientManagement,
            [Description("Site Handlers")]
            SiteHandlers,
            [Description("Page Settings")]
            PageSettings
        }

        public enum ToastMessagesList
        {
            [Description("Passwords are not matching.")]
            PasswordsNotMatching,
            [Description("Route Created Successfully!")]
            RoutesCreated,
            [Description("Route Updated Successfully!")]
            RoutesUpdated,
            [Description("Route deactivated Successfully!")]
            RoutesDeactivate,
            [Description("TemplateControl")]
            TemplateControl,
            [Description("TemplateSubControl")]
            TemplateSubControl,
            [Description("Sub Control Audit Completed.")]
            SubControlAuditComplete,
            [Description("Walkthrough has not been initiated yet.")]
            WalkthroughNotInitiated,
            [Description("Please attach file.")]
            AttachDocument,
            [Description("Document type is mandatory.")]
            DocumentTypeRequired,
            [Description("You cannot edit ongoing audits.")]
            OngoingAuditEdit,
            [Description("You cannot edit completed audits.")]
            CompletedAuditEdit,
            [Description("Please assign Auditor(s) and Auditee(s) to Control.")]
            ControlAuditorAuditeeRequired,
            [Description("Please assign Auditee(s) to SubControl.")]
            SubControlAuditorAuditeeRequired,
            [Description("Control '{0}' requires at least one subcontrol.")]
            ControlRequiresOneSubcontrolToDelete,
            [Description("Control '{0}' contains a subcontrol under it.")]
            ControlContainsOneSubcontrol,
            [Description("Please select effective status to close workflow.")]
            EffectiveStatusRequireToClose,
            [Description("Escalation Paused Successfully.")]
            EscalationInActive,
            [Description("Reminder Paused Successfully.")]
            ReminderInActive,
            [Description("Escalation Resumed Successfully.")]
            EscalationResumed,
            [Description("Reminder Resumed Successfully.")]
            ReminderResumed,
            [Description("Escalation Updated Successfully.")]
            UpdateEscalation,
            [Description("Reminder Updated Successfully.")]
            UpdateReminder,
            [Description("Auditor and Auditee cannot be the same.")]
            SameAuditorAuditeeExists,
            [Description("Auditee and Auditor cannot be the same.")]
            SameAuditeeAuditorExists,
            [Description("Subcontrol Closed Successfully.")]
            SubControlCloseSuccess,
            [Description("Overall Control Effectiveness status cannot be Effective.")]
            OverallEffectiveStatus,
            [Description("Industry updated successfully.")]
            IndustryUpdated,
            [Description("District information saved successfully!")]
            DHBUpdated,
            [Description("District deactivated successfully.")]
            DhbDeactivated,
            [Description("Referral Source information saved successfully!")]
            ReferrerUpdated,
            [Description("Referral Source created successfully.")]
            ReferrerCreated,
            [Description("Industry created successfully.")]
            IndustryCreated,
            [Description("District created successfully!")]
            DHBCreated,
            [Description("Vendor updated successfully.")]
            VendorUpdated,
            [Description("Vendor created successfully.")]
            VendorCreated,
            [Description("Control created successfully.")]
            ControlCreated,
            [Description("Control updated successfully.")]
            ControlUpdated,
            [Description("Application created successfully.")]
            ApplicationCreated,
            [Description("Application updated successfully.")]
            ApplicationUpdated,
            [Description("Template created successfully.")]
            TemplateCreated,
            [Description("Description cannot be more than 500 characters.")]
            DescriptionFileMaxLength,
            [Description("Description cannot be more than 5000 characters.")]
            DescriptionMaxLength,
            [Description("At least one control needs to be mapped with audit template to create new audit.")]
            ControlRequiredWhileAuditCreation,
            [Description("At least one control needs to be mapped with audit template to update audit.")]
            ControlRequiredWhileAuditupdate,
            [Description("Control(s) mapped successfully.")]
            ControlMapppedSuccess,
            [Description("Please wait for Auditor to submit control effectiveness.")]
            ControlEffectivenessPending,
            [Description("Sub Controls added Successfully.")]
            SubControlsaddedSuccessfully,
            [Description("Sub Controls updated Successfully.")]
            SubControlsupdatedSuccessfully,
            [Description("Create Domain")]
            CreateDomain,
            [Description("Domain updated successfully.")]
            DomainUpdated,
            [Description("Domain created successfully.")]
            DomainCreatedsuccess,
            [Description("Kitchen deactivated successfully!")]
            KitchenDeactivated,
            [Description("Kitchen created successfully!")]
            KitchenCreated,
            [Description("Exit Reason deactivated successfully!")]
            ExitReasonDeactivated,
            [Description("Exit Reason created successfully!")]
            ExitReasonCreated,
            [Description("Driver Association created successfully!")]
            DriverAssociationCreated,
            [Description("Driver Association deactivated successfully!")]
            DriverAssociationDeactivated,
            [Description("Driver Association updated successfully!")]
            DriverAssociationUpdated,
            [Description("Meal Type created successfully!")]
            MealTypeCreated,
            [Description("Meal Type deactivated successfully!")]
            MealTypeDeactivated,
            [Description("Meal Type updated successfully!")]
            MealTypeUpdated,
            [Description("Special Instruction created successfully!")]
            SpecialInstructionCreated,
            [Description("Special Instruction information saved successfully!")]
            SpecialInstructionUpdated,
            [Description("Special Instruction deactivated successfully.")]
            SpecialInstructionDeactived,
            [Description("Meal Price created successfully!")]
            MealPriceCreated,
            [Description("Meal Price deleted successfully!")]
            MealPriceDeleted,
            [Description("Meal Price information saved successfully!")]
            MealPriceUpdated,
            [Description("Ethnicity created successfully!")]
            EthnicityCreated,
            [Description("Ethnicity information saved successfully!")]
            EthnicityUpdated,
            [Description("Meal details updated successfully!")]
            MealDetailsUpdated,
            [Description("Meal details added successfully!")]
            MealDetailsCreated,
            [Description("Call log information saved successfully!")]
            CallLogsUpdated,
            [Description("Call log saved successfully!")]
            CallLogCreated,
            [Description("Call log deleted successfully!")]
            CallLogDeleted,
            [Description("Feedback saved successfully!")]
            FeedbackAdded,
            [Description("Select feedback type first.")]
            FeedbackTypeSelect,
            [Description("Please enter feedback first.")]
            EnterFeedback,
            [Description("Feedback information saved successfully!")]
            FeedbackUpdated,
            [Description("Feedback deleted successfully!")]
            FeedbackDeleted,
            [Description("City created successfully!")]
            CityCreated,
            [Description("City deactivated successfully!")]
            CityDeactivated,
            [Description("City updated successfully!")]
            CityUpdated,
            [Description("Client Info created successfully!")]
            ClientCreated,
            [Description("Client Info updated successfully!")]
            ClinetInfoUpdated,
            [Description("Ethnicity deleted successfully!")]
            EthnicityDeleted,
            [Description("User deactivated successfully.")]
            UserDeactivated,
            [Description("User created successfully.")]
            UserCreated,
            [Description("User updated successfully.")]
            UserUpdated,
            [Description("Start date can't be greater than end date.")]
            StartDateGreaterEndDate,
            [Description("Please fill all required field first.")]
            FillRequiredFields,
            [Description("Exception created successfully!")]
            ExceptionCreated,
            [Description("Exception updated successfully!")]
            ExceptionUpdated,
            [Description("Exception deleted successfully!")]
            ExceptionDeleted,
            [Description("Email Sent Successfully")]
            EmailSent,
            [Description("Email Sent failed!!")]
            EmailSentFailed,
            [Description("Unable to download the Report")]
            UnableToDownload,
            [Description("Are you sure you want to cancel changes ? NOTE: ( Please ignore this confirmation except when you are leaving this entire page. Kindly Click 'Yes' and Proceed )")]
            AddCallLogPopupMessage,
            [Description("No Records found for these input provided.")]
            NoRecordFound,
            [Description("Referrer Name already exists.")]
            ReferrerNameExists,
            [Description("District email id is already exist.")]
            DHBEmailExist,
            [Description("Please select a Meal Type")]
            SelectMealType,
            [Description("Tray List Report Downloaded Successfully")]
            TrayListDownloaded,
            [Description("Oops!! Something Went Wrong.")]
            SomethingWentWrong,
            [Description("Call logs date should be leas then current date.")]
            CallLogDate,
            [Description("Route information saved successfully!")]
            RouteINfo,
            [Description("City information saved successfully!")]
            CityINfo,
            [Description("Meal Type information saved successfully!")]
            MealINfo,
            [Description("Driver Association information saved successfully!")]
            DriverINfo,
            [Description("Are you sure you want to deactivate this Meal Type?")]
            MealTypeDeactive,
            [Description("Are you sure you want to deactivate this User?")]
            DeactiveUserConfirmation,
            [Description("User information saved successfully!")]
            UserEditSuccess,
            [Description("Are you sure you want to cancel changes?")]
            CancelConfirmation,
            [Description("Are you sure you want to deactivate this Kitchen?")]
            DeactiveKitchenConfirmation,
            [Description("Kitchen information saved successfully!")]
            KitchenEditSuccess,
            [Description("Are you sure you want to deactivate this Exit Reason?")]
            DeactiveExitConfirmation,
            [Description("Exit Reason saved successfully!")]
            ExitEditSuccess,
            [Description("Are you sure you want to delete this?")]
            DeleteConfirmation,
            [Description("This kitchen name is already in use.")]
            DuplicateKitchen,
            [Description("This user email is already in use.")]
            DuplicateUser,
            [Description("Password must be at least 8 characters and include at least two of the following: lowercase letter, uppercase letter, digit, or special character.")]
            PasswordToast,
            [Description("Exit Reason already exists.")]
            DuplicateExitReason,
            [Description("Sequence number updated successfully!")]
            SequenceNumber,
            [Description("Referral Source deactivated successfully.")]
            ReferrerDeactivated,
            [Description("Please enter remarks.")]
            EnterCreditMeal,
            [Description("Remark must start with 'x001 Credited ' followed by your remarks text.")]
            EnterValidCreditMealRemarkValue,
            [Description("Meal credited to the client successfully.")]
            CreditMealAdded,
            [Description("Referral created successfully!")]
            ReferralCreated,
            [Description("Referral updated successfully!")]
            ReferralUpdated,
            [Description("Referral form saved as a draft successfully.")]
            ReferralDraft,
            [Description("Email id is already exist.")]
            ReferralEmailExist,
        }

        public enum TODTOE
        {
            [Description("Combined")]
            Combined,
            [Description("Seperated")]
            Seperated
        }

        public enum ButtonLabelText
        {
            [Description("Create Password")]
            CreatePasswordLabel,
            [Description("Reset Password")]
            ResetPasswordLabel,
            [Description("Link Expired")]
            LinkExpired,
            [Description("Control Effectiveness")]
            ControlEffectiveness,
            [Description("Test Result")]
            TestResult
        }
        public enum MealCategoryNames
        {
            [Description("Main Meal Selection")]
            MainMeal,
            [Description("Dessert Section (Optional)")]
            Desert,
            [Description("Frozen Meal Selection (Optional)")]
            FrozenMeal,
            [Description("Frozen Dessert Selection (Optional)")]
            FrozenDessert,

        }
        public enum MealFeedBack
        {
            [Description("Food Related")]
            FoodRelated,
            [Description("Food Delivery Related")]
            FoodDeliveryRelated,
            [Description("Account Related")]
            AccountRelated,
            [Description("Client Service Related")]
            ClientServiceRelated,
            [Description("Custom")]
            Custom,

        }

        public enum SessionKeys
        {
            [Description("DhbId")]
            DhbId,
            [Description("DhbViewOnly")]
            DhbViewOnly,
            [Description("TotalCountDhb")]
            TotalCountDhb,
            [Description("EthnicityId")]
            EthnicityId,
            [Description("EthnicityViewOnly")]
            EthnicityViewOnly,
            [Description("TotalEthnicityRecords")]
            TotalEthnicityRecords,
            [Description("SpecialInsId")]
            SpecialInsId,
            [Description("specialInsViewOnly")]
            SpecialInsViewOnly,
            [Description("TotalCountSpecial")]
            TotalCountSpecial,
            [Description("MealPriceId")]
            MealPriceId,
            [Description("MealViewOnly")]
            MealViewOnly,
            [Description("TotalCountMealPrice")]
            TotalCountMealPrice,
            [Description("ReferrerId")]
            ReferrerId,
            [Description("ReferrerViewOnly")]
            ReferrerViewOnly,
            [Description("TotalCountReferral")]
            TotalCountReferral,
            [Description("KitchenId")]
            KitchenId,
            [Description("KitchenViewOnly")]
            KitchenViewOnly,
            [Description("ExitId")]
            ExitId,
            [Description("ExitViewOnly")]
            ExitViewOnly,
            [Description("ClientViewOnly")]
            ClientViewOnly,
            [Description("ClientId")]
            ClientId,
            [Description("IsFromDashboard")]
            IsFromDashboard,
            [Description("TotalCountClient")]
            TotalCountClient,

        }

        public enum ClientTabs
        {
            [Description("BasicDetails")]
            BasicDetails,
            [Description("AdditionalInfo")]
            AdditionalInfo,
            [Description("MealDetails")]
            MealDetails,
            [Description("MealHistory")]
            MealHistory,
            [Description("Exceptions")]
            Exceptions,
            [Description("CallLogs")]
            CallLogs,
            [Description("ShowAllCallLog")]
            ShowAllCallLog,
            [Description("ShowCallLogWithDates")]
            ShowCallLogWithDates,
            [Description("ShowAllException")]
            ShowAllException,
            [Description("ShowExceptionWithDates")]
            ShowExceptionWithDates,

        }
        public enum PopupTitles
        {
            [Description("Call Log Details")]
            CallLogDetails,
            [Description("Edit Call Log")]
            EditCallLog,
            [Description("New Call Log")]
            NewCallLog,
            [Description("Are you sure you want to delete this?")]
            DeleteConfirmation,
            [Description("Exception Details")]
            ExceptionDetails,
            [Description("Edit Exception")]
            EditException,
            [Description("New Exception")]
            NewException,



        }
    }
}