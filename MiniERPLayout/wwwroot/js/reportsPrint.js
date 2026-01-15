// Print and PDF Export functionality for Reports
window.reportsPrint = {
    printReport: function (reportContentId) {
        const printContents = document.getElementById(reportContentId).innerHTML;
        const originalContents = document.body.innerHTML;
        
        // Create a print-friendly version
        const printWindow = window.open('', '_blank');
        printWindow.document.write(`
            <!DOCTYPE html>
            <html>
            <head>
                <title>MiniERP - Reports</title>
                <style>
                    @media print {
                        @page {
                            size: A4;
                            margin: 1cm;
                        }
                        body {
                            font-family: Arial, sans-serif;
                            font-size: 12pt;
                            color: #000;
                        }
                        .print-header {
                            text-align: center;
                            margin-bottom: 30px;
                            border-bottom: 2px solid #000;
                            padding-bottom: 10px;
                        }
                        .print-header h1 {
                            margin: 0;
                            font-size: 24pt;
                        }
                        .print-date {
                            font-size: 10pt;
                            color: #666;
                        }
                        .stat-card {
                            border: 1px solid #ddd;
                            padding: 15px;
                            margin-bottom: 15px;
                            page-break-inside: avoid;
                        }
                        .card {
                            border: 1px solid #ddd;
                            margin-bottom: 20px;
                            page-break-inside: avoid;
                        }
                        .card-header {
                            background-color: #f5f5f5;
                            padding: 10px;
                            font-weight: bold;
                            border-bottom: 1px solid #ddd;
                        }
                        .card-body {
                            padding: 15px;
                        }
                        table {
                            width: 100%;
                            border-collapse: collapse;
                            margin-top: 10px;
                            font-size: 10pt;
                        }
                        th, td {
                            border: 1px solid #ddd;
                            padding: 8px;
                            text-align: left;
                        }
                        th {
                            background-color: #f5f5f5;
                            font-weight: bold;
                        }
                        .badge {
                            padding: 4px 8px;
                            border-radius: 3px;
                            font-size: 9pt;
                        }
                        .progress {
                            height: 20px;
                            background-color: #e0e0e0;
                            border-radius: 3px;
                            overflow: hidden;
                        }
                        .progress-bar {
                            height: 100%;
                            background-color: #007bff;
                            text-align: center;
                            line-height: 20px;
                            color: white;
                            font-size: 9pt;
                        }
                        .no-print {
                            display: none !important;
                        }
                        .metric-box {
                            border: 1px solid #ddd;
                            padding: 10px;
                            text-align: center;
                            margin-bottom: 10px;
                        }
                        .row {
                            display: flex;
                            flex-wrap: wrap;
                            margin: -5px;
                        }
                        .col-md-3, .col-md-4, .col-md-6 {
                            flex: 0 0 25%;
                            padding: 5px;
                            box-sizing: border-box;
                        }
                        .col-md-3 {
                            flex: 0 0 25%;
                        }
                        .col-md-4 {
                            flex: 0 0 33.333%;
                        }
                        .col-md-6 {
                            flex: 0 0 50%;
                        }
                        .alert {
                            padding: 10px;
                            margin-bottom: 15px;
                            border: 1px solid;
                            border-radius: 4px;
                        }
                        .alert-warning {
                            background-color: #fff3cd;
                            border-color: #ffc107;
                        }
                        .alert-success {
                            background-color: #d4edda;
                            border-color: #28a745;
                        }
                        @media print {
                            .page-break {
                                page-break-after: always;
                            }
                        }
                    }
                </style>
            </head>
            <body>
                <div class="print-header">
                    <h1>MiniERP - System Reports</h1>
                    <div class="print-date">Generated: ${new Date().toLocaleString()}</div>
                </div>
                ${printContents}
            </body>
            </html>
        `);
        
        printWindow.document.close();
        
        // Wait for content to load, then print
        setTimeout(() => {
            printWindow.print();
            printWindow.close();
        }, 250);
    },
    
    exportToPDF: function (reportContentId, fileName) {
        // For PDF export, we'll use the browser's print to PDF feature
        // This is the most compatible approach across browsers
        
        const printContents = document.getElementById(reportContentId).innerHTML;
        const printWindow = window.open('', '_blank');
        const currentDate = new Date().toLocaleDateString();
        const currentTime = new Date().toLocaleTimeString();
        
        printWindow.document.write(`
            <!DOCTYPE html>
            <html>
            <head>
                <title>MiniERP - Reports - ${fileName || currentDate}</title>
                <meta charset="UTF-8">
                <style>
                    @page {
                        size: A4;
                        margin: 1.5cm;
                    }
                    body {
                        font-family: 'Segoe UI', Arial, sans-serif;
                        font-size: 11pt;
                        color: #000;
                        line-height: 1.4;
                    }
                    .print-header {
                        text-align: center;
                        margin-bottom: 30px;
                        border-bottom: 3px solid #3b82f6;
                        padding-bottom: 15px;
                    }
                    .print-header h1 {
                        margin: 0;
                        font-size: 26pt;
                        color: #1f2937;
                    }
                    .print-date {
                        font-size: 10pt;
                        color: #6b7280;
                        margin-top: 5px;
                    }
                    .stat-card {
                        border: 1px solid #ddd;
                        padding: 15px;
                        margin-bottom: 15px;
                        page-break-inside: avoid;
                        border-left: 4px solid #3b82f6;
                    }
                    .card {
                        border: 1px solid #ddd;
                        margin-bottom: 25px;
                        page-break-inside: avoid;
                        border-radius: 4px;
                        overflow: hidden;
                    }
                    .card-header {
                        background-color: #f9fafb;
                        padding: 12px 15px;
                        font-weight: bold;
                        font-size: 13pt;
                        border-bottom: 2px solid #e5e7eb;
                        color: #1f2937;
                    }
                    .card-body {
                        padding: 15px;
                    }
                    table {
                        width: 100%;
                        border-collapse: collapse;
                        margin-top: 10px;
                        font-size: 10pt;
                        page-break-inside: auto;
                    }
                    thead {
                        display: table-header-group;
                    }
                    tbody {
                        display: table-row-group;
                    }
                    tr {
                        page-break-inside: avoid;
                        page-break-after: auto;
                    }
                    th, td {
                        border: 1px solid #ddd;
                        padding: 8px 10px;
                        text-align: left;
                    }
                    th {
                        background-color: #f9fafb;
                        font-weight: bold;
                        color: #374151;
                    }
                    .badge {
                        padding: 4px 8px;
                        border-radius: 3px;
                        font-size: 9pt;
                        display: inline-block;
                    }
                    .bg-secondary { background-color: #6b7280; color: white; }
                    .bg-info { background-color: #0dcaf0; color: white; }
                    .bg-warning { background-color: #ffc107; color: black; }
                    .bg-success { background-color: #28a745; color: white; }
                    .bg-dark { background-color: #212529; color: white; }
                    .bg-danger { background-color: #dc3545; color: white; }
                    .progress {
                        height: 22px;
                        background-color: #e5e7eb;
                        border-radius: 3px;
                        overflow: hidden;
                        margin: 5px 0;
                    }
                    .progress-bar {
                        height: 100%;
                        background-color: #3b82f6;
                        text-align: center;
                        line-height: 22px;
                        color: white;
                        font-size: 9pt;
                        font-weight: 500;
                    }
                    .bg-success { background-color: #10b981 !important; }
                    .metric-box {
                        border: 1px solid #ddd;
                        padding: 12px;
                        text-align: center;
                        margin-bottom: 10px;
                        background-color: #f9fafb;
                    }
                    .metric-label {
                        font-size: 9pt;
                        color: #6b7280;
                        margin-bottom: 5px;
                    }
                    .metric-value {
                        font-size: 16pt;
                        font-weight: bold;
                        color: #1f2937;
                    }
                    .row {
                        display: flex;
                        flex-wrap: wrap;
                        margin: -5px;
                    }
                    .col-md-3, .col-md-4, .col-md-6 {
                        padding: 5px;
                        box-sizing: border-box;
                    }
                    .col-md-3 {
                        flex: 0 0 25%;
                    }
                    .col-md-4 {
                        flex: 0 0 33.333%;
                    }
                    .col-md-6 {
                        flex: 0 0 50%;
                    }
                    .alert {
                        padding: 12px;
                        margin-bottom: 15px;
                        border: 1px solid;
                        border-radius: 4px;
                    }
                    .alert-warning {
                        background-color: #fff3cd;
                        border-color: #ffc107;
                        color: #856404;
                    }
                    .alert-success {
                        background-color: #d4edda;
                        border-color: #28a745;
                        color: #155724;
                    }
                    .text-danger {
                        color: #dc3545;
                    }
                    h6 {
                        font-size: 12pt;
                        font-weight: bold;
                        margin-top: 20px;
                        margin-bottom: 10px;
                        color: #1f2937;
                    }
                    @media print {
                        .page-break {
                            page-break-after: always;
                        }
                    }
                </style>
            </head>
            <body>
                <div class="print-header">
                    <h1>MiniERP - System Reports</h1>
                    <div class="print-date">Generated: ${currentDate} at ${currentTime}</div>
                </div>
                ${printContents}
            </body>
            </html>
        `);
        
        printWindow.document.close();
        
        // Wait for content to load, then trigger print (which allows saving as PDF)
        setTimeout(() => {
            printWindow.print();
            // After print dialog, close the window
            setTimeout(() => {
                printWindow.close();
            }, 1000);
        }, 500);
    }
};
