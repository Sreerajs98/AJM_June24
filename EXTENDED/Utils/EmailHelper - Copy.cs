using AJM.Extended.DTOs;
using AJM.Extended.DTOs;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Utils
{
    public static class EmailTemplateHelperCopy
    {
        public static string GeneratePhaseStatusEmail(
            string jobNumber,
            List<PhaseStatusBulkEmailRow_Dto> rows,
            string updatedBy)
        {
            string htmlTemplate = File.ReadAllText(@"DEPENDENCIES/Templates/Emails_Templates/AJM_BULK_ALERT.html");

            var sbRows = new StringBuilder();

            foreach (var r in rows)
            {
                string rowClass = r.HighlightRed ? "highlight-red" : "";
                sbRows.Append("<tr class='" + rowClass + "'>");
                sbRows.AppendFormat("<td>{0}</td>", r.Phase ?? "");
                sbRows.AppendFormat("<td>{0}</td>", r.CurrentStatus ?? "");
                sbRows.AppendFormat("<td>{0}</td>", r.CompletedDate ?? "");
                sbRows.AppendFormat("<td>{0}</td>", r.ScheduledDate ?? "");
                sbRows.AppendFormat("<td>{0}</td>", r.EarlierStatus ?? "");
                sbRows.Append("</tr>");
            }

            string tableRows = sbRows.ToString();

            var html = new StringBuilder();

            html.Append(
@"<!DOCTYPE html>
<html>
<head>
<meta charset='UTF-8' />
<title>AJM Phase Status Change Alert</title>
<style>
    body { font-family: Arial, sans-serif; margin:0; padding:0; background-color:#f5f5f5; }
    .container { width:1000px; margin:0 auto; background-color:#ffffff; border-collapse:collapse; }
    .header { background-color:#1E9BD7; padding:18px 20px; color:white; font-weight:bold; }
    .job-info { width:100%; text-align:center; font-weight:bold; padding:12px 0; }
    .status-table { width:100%; border-collapse:collapse; border:1px solid #ccc; }
    .status-table th, .status-table td { border:1px solid #ccc; padding:6px; text-align:center; }
    .status-table th { background-color:#e6e6e6; font-weight:bold; }
    .highlight-red { color:red; font-weight:bold; }
    .updated-by { padding:20px; font-size:14px; }
</style>
</head>
<body>
    <table width='100%' cellpadding='0' cellspacing='0'>
        <tr><td align='center'>
            <table class='container'>
                <tr><td class='header'><h2 style='margin:0;'>AJM Phase Status Change Alert</h2></td></tr>
                <tr><td>
<br/>
                    <div class='job-info'>Job: " + jobNumber + @"</div>
                </td></tr>
                <tr><td style='padding:0 20px 20px 20px;'>
                    <table class='status-table'>
                        <tr>
                            <th>Phase/Building</th>
                            <th>Current Status</th>
                            <th>Status Change Date</th>
                            <th>Scheduled Date</th>
                            <th>Previous Status</th>
                        </tr>"
            );

            // Insert rows
            html.Append(tableRows);

            html.Append(
@"           </table>
                </td></tr>
                <tr><td class='updated-by'>Updated by: <strong>" + (updatedBy ?? "") + @"</strong></td></tr>
            </table>
        </td></tr>
    </table>
</body>
</html>"
            );

            return html.ToString();
        }

        public static string TestEmailTemp()
        {
            var rows = new List<PhaseStatusBulkEmailRow_Dto>
            {
                new PhaseStatusBulkEmailRow_Dto
                {
                    Phase = "001",
                    CurrentStatus = "AIP",
                    CompletedDate = "5-Nov-25",
                    ScheduledDate = "20-Nov-25",
                    EarlierStatus = "JIE",
                    HighlightRed = true
                },
                new PhaseStatusBulkEmailRow_Dto
                {
                    Phase = "101",
                    CurrentStatus = "JIE",
                    HighlightRed = false
                }
            };

            return GeneratePhaseStatusEmail("SN-A1039-01", rows, "John Doe");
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