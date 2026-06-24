using AJM.Extended.DTOs;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace Utils
{
    public static class EmailTemplateHelper
    {
        // Adjust path as needed for your deployment
        static string BulkEmailTemplateFilePath = "DEPENDENCIES/Templates/Emails_Templates/AJM_BULK_ALERT.html";

        static string BSU_Bdg_TemplateFilePath = "DEPENDENCIES/Templates/Emails_Templates/AJM_BSU_BDG_Template.html";


        /// <summary>
        /// Builds the full HTML body for the Phase Status email.
        /// </summary>
        /// <param name="rows">Rows to render in the table.</param>
        /// <param name="updatedByName">Name of the user who updated.</param>
        /// <param name="updatedByEmail">Email of the user who updated.</param>
        /// <returns>Ready-to-send HTML string.</returns>
        public static string Build_BSU_BDG_EmailBody(
            string JobCode,
            IList<BSU_BDG_EmailRow_Dto> rows,
            string updatedByName,
            string updatedByEmail
        )
        {
            if (rows == null)
                rows = new List<BSU_BDG_EmailRow_Dto>();

            if (!File.Exists(BSU_Bdg_TemplateFilePath))
                throw new FileNotFoundException("Template file not found.", BSU_Bdg_TemplateFilePath);

            // 1. Read the HTML template
            string template = File.ReadAllText(BSU_Bdg_TemplateFilePath, Encoding.UTF8);

            // 2. Build table rows
            var sb = new StringBuilder();

            foreach (var row in rows)
            {
                string buildingCode = Safe(row.BuildingCode);
                string prevStatus = Safe(row.EarlierStatus);
                string currStatus = Safe(row.CurrentStatus);
                string schedDate = Safe(row.ScheduledDate);
                string completed = Safe(row.CompletedDate);
                string started = Safe(row.ActualStartDate);
                string updatedDate = Safe(row.UpdatedDate);

                string highlightClass = row.HighlightRed ? "status-red" : "";

                // Highlight all columns except Phase
                // "<td class=\"" + highlightClass + "\">" + started + "</td>" +
                sb.AppendLine(
                    "<tr>" +
                        "<td class=\"phase-col\">" + buildingCode + "</td>" +
                        "<td class=\"text-center col-earlier\">" + prevStatus + "</td>" +
                        "<td class=\"text-center " + highlightClass + "\">" + currStatus + "</td>" +
                        "<td class=\"" + highlightClass + "\">" + schedDate + "</td>" +
                        "<td class=\"" + highlightClass + "\">" + completed + "</td>" +
                        "<td class=\"" + highlightClass + "\">" + updatedDate + "</td>" +
                    "</tr>"
                );
            }

            // 3. Replace placeholders
            string finalBody = template
                .Replace("{{ROWS}}", sb.ToString())
                .Replace("{{UPDATED_BY_NAME}}", Safe(updatedByName))
                .Replace("{{UPDATED_BY_EMAIL}}", Safe(updatedByEmail));

            return finalBody;
        }
        public static string BuildPhaseStatusEmailBody(
                  string buildingCode,
                  IList<PhaseStatusBulkEmailRow_Dto> rows,
                  string updatedByName,
                  string updatedByEmail
              )
        {
            if (rows == null)
                rows = new List<PhaseStatusBulkEmailRow_Dto>();

            if (!File.Exists(BulkEmailTemplateFilePath))
                throw new FileNotFoundException("Template file not found.", BulkEmailTemplateFilePath);

            // 1. Read the HTML template
            string template = File.ReadAllText(BulkEmailTemplateFilePath, Encoding.UTF8);

            // 2. Build table rows
            var sb = new StringBuilder();

            foreach (var row in rows)
            {
                string phase = Safe(row.Phase);
                string prevStatus = Safe(row.EarlierStatus);
                string currStatus = Safe(row.CurrentStatus);
                string schedDate = Safe(row.ScheduledDate);
                string completed = Safe(row.CompletedDate);
                string started = Safe(row.ActualStartDate);
                string updatedDate = Safe(row.UpdatedDate);

                string highlightClass = row.HighlightRed ? "status-red" : "";

                // Highlight all columns except Phase
                // "<td class=\"" + highlightClass + "\">" + started + "</td>" +
                sb.AppendLine(
                    "<tr>" +
                        "<td class=\"phase-col\">" + phase + "</td>" +
                        "<td class=\"text-center col-earlier\">" + prevStatus + "</td>" +
                        "<td class=\"text-center " + highlightClass + "\">" + currStatus + "</td>" +
                        "<td class=\"" + highlightClass + "\">" + schedDate + "</td>" +
                        "<td class=\"" + highlightClass + "\">" + completed + "</td>" +
                        "<td class=\"" + highlightClass + "\">" + updatedDate + "</td>" +
                    "</tr>"
                );
            }

            // 3. Replace placeholders
            string finalBody = template
                .Replace("{{ROWS}}", sb.ToString())
                .Replace("{{UPDATED_BY_NAME}}", Safe(updatedByName))
                .Replace("{{UPDATED_BY_EMAIL}}", Safe(updatedByEmail));

            return finalBody;
        }

        /// <summary>
        /// HTML-encodes and null-protects values (Framework 4.5 safe)
        /// </summary>
        private static string Safe(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "";
            return WebUtility.HtmlEncode(value);
        }

        // Simple test method
        public static void TestEmailTemp()
        {
            var rows = new List<PhaseStatusBulkEmailRow_Dto>
            {
                new PhaseStatusBulkEmailRow_Dto
                {
                    Phase = "001",
                    EarlierStatus = "AIP",
                    CurrentStatus = "AIC",
                    ScheduledDate = "20-Nov-25",
                    CompletedDate = "05-Nov-25",
                    UpdatedDate = "05-Nov-25 02:55 PM",
                    HighlightRed = true
                },
                new PhaseStatusBulkEmailRow_Dto
                {
                    Phase = "001",
                    EarlierStatus = "JIE",
                    CurrentStatus = "AIP",
                    ScheduledDate = "20-Nov-25",
                    CompletedDate = "05-Nov-25",
                    UpdatedDate = "05-Nov-25 02:55 PM",
                    HighlightRed = false
                }
            };

            var htmlTemp = BuildPhaseStatusEmailBody("buildingCode",
                rows,
                "John Doe",
                "raz.muhammad@acero.ae"
            );

          //  EmailSender.Send_BulkEmailUpdated("Subject", htmlTemp);
        }
    }
}


//using AJM.Extended.DTOs;
//using System.Collections.Generic;
//using System.Text;

//namespace Utils
//{
//    public static class EmailTemplateHelper
//    {
//        public static string GeneratePhaseStatusEmail(
//            string jobNumber,
//            List<PhaseStatusRow> rows,
//            string updatedBy)
//        {
//            var sbRows = new StringBuilder();

//            foreach (var r in rows)
//            {
//                string style = r.HighlightRed ? "color:red; font-weight:bold;" : "";

//                sbRows.Append("<tr>");
//                sbRows.AppendFormat("<td style='border:1px solid #ccc; {0}'>{1}</td>", style, r.Phase);
//                sbRows.AppendFormat("<td style='border:1px solid #ccc; {0}'>{1}</td>", style, r.CurrentStatus);
//                sbRows.AppendFormat("<td style='border:1px solid #ccc; {0}'>{1}</td>", style, r.StatusChangeDate);
//                sbRows.AppendFormat("<td style='border:1px solid #ccc; {0}'>{1}</td>", style, r.ScheduledDate);
//                sbRows.AppendFormat("<td style='border:1px solid #ccc; {0}'>{1}</td>", style, r.PreviousStatus);
//                sbRows.Append("</tr>");
//            }

//            string tableRows = sbRows.ToString();

//            // Now build entire HTML
//            var html = new StringBuilder();

//            html.Append(
//    "<!DOCTYPE html>" +
//    "<html>" +
//    "<head><meta charset='UTF-8' /><title>AJM Phase Status Change Alert</title></head>" +
//    "<body style='font-family: Arial, sans-serif; margin:0; padding:0; background-color:#f5f5f5;'>" +

//    " <table width='100%' cellpadding='0' cellspacing='0' style='background-color:#f5f5f5; padding:20px 0;'><tr><td align='center'>" +

//    " <table width='680' cellpadding='0' cellspacing='0' style='background-color:#ffffff; border-collapse:collapse;'>" +

//    " <tr><td style='background-color:#1E9BD7; padding:18px 20px;'>" +
//    " <h2 style='margin:0; color:white; font-weight:bold;'>AJM Phase Status Change Alert</h2>" +
//    " </td></tr>" +

//    " <tr><td style='padding:20px;'>" +
//    " <table width='100%' cellpadding='5' cellspacing='0' style='border-collapse:collapse;'>" +
//    " <tr>" +
//    " <td style='width:70px; font-weight:bold;'>Job:</td>" +
//    string.Format("<td style='border:1px solid #ccc; padding:8px; font-size:18px; text-align:center;'>{0}</td>", jobNumber) +
//    " </tr>" +
//    " </table>" +
//    " </td></tr>" +

//    " <tr><td style='padding:0 20px 20px 20px;'>" +

//    " <table width='100%' cellpadding='6' cellspacing='0' style='border-collapse:collapse; border:1px solid #ccc;'>" +
//    " <tr style='background-color:#e6e6e6; text-align:center; font-weight:bold;'>" +
//    " <td style='border:1px solid #ccc;'>Phase/Building</td>" +
//    " <td style='border:1px solid #ccc;'>Current Status</td>" +
//    " <td style='border:1px solid #ccc;'>Status Change Date</td>" +
//    " <td style='border:1px solid #ccc;'>Scheduled Date</td>" +
//    " <td style='border:1px solid #ccc;'>Previous Status</td>" +
//    " </tr>"
//    );

//            // INSERT ROWS
//            html.Append(tableRows);

//            html.Append(
//    " </table>" +
//    " </td></tr>" +

//    string.Format("<tr><td style='padding:20px; font-size:14px;'>Updated by: <strong>{0}</strong></td></tr>", updatedBy) +

//    " </table>" +
//    " </td></tr></table>" +

//    "</body></html>"
//    );

//            return html.ToString();
//        }
 
    
    
//         public static string TestEmailTemp()
//        {
//            var rows = new List<PhaseStatusRow>();

//            rows.Add(new PhaseStatusRow
//            {
//                Phase = "001",
//                CurrentStatus = "AIP",
//                StatusChangeDate = "5-Nov-25",
//                ScheduledDate = "20-Nov-25",
//                PreviousStatus = "JIE",
//                HighlightRed = false
//            });

//            rows.Add(new PhaseStatusRow
//            {
//                Phase = "101",
//                CurrentStatus = "JIE"
//            });

//            string html = EmailTemplateHelper.GeneratePhaseStatusEmail(
//                "SN-A1039-01",
//                rows,
//                "John Doe"
//            );

//            return html;

//        }
//    }
//}