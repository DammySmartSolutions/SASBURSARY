$(document).ready(function () {
            var CheckCookieValue = document.cookie.split(';');
            
            var companyid = CheckCookieValue[0].toString().split('=');
            var getValue = companyid[1];
            var params = { vcompanyid: getValue };
         $.ajax({  
             type: "POST",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             cache: false,
             data: JSON.stringify(params),
             url: "WebService/DataService.asmx/LoadRegCompanyInfo",
             success: function (mdata) {
                      datatableVariable = $('#table').DataTable({
                     data: mdata,
                     columns: [  
                         { 'data': 'Companyid' },
                         { 'data': 'Company_Name' }
                     ]
                      })
                       // , { 'data': 'lastName' },  
                         
                       //  { 'data': 'gender' },  
                       //  { 'data': 'emailId' },  
                       //  { 'data': 'telephoneNumber' }
                        
                        // {  
                          //   'data': 'dateOfBirth', 'render': function (date) {  
                             //    var date = new Date(parseInt(date.substr(6)));  
                             //    var month = date.getMonth() + 1;  
                             //    return date.getDate() + "/" + month + "/" + date.getFullYear();  
                             //}  
                     // }
             //     {  
             //                'data': 'feesPaid', 'render': function (feesPaid) {  
             //        return '$ ' + feesPaid;  
             //    }  
             //}, ]  
               
                 ;
                 $('#table tfoot th').each(function () {
                     var placeHolderTitle = $('#table thead th').eq($(this).index()).text();
                     $(this).html('<input type="text" class="form-control input input-sm" placeholder = "Search ' + placeHolderTitle + '" />');  
                 });  
                 datatableVariable.columns().every(function () {  
                     var column = this;  
                     $(this.footer()).find('input').on('keyup change', function () {  
                         column.search(this.value).draw();  
                     });  
                 });  
                 $('.showHide').on('click', function () {  
                     var tableColumn = datatableVariable.column($(this).attr('data-columnindex'));  
                     tableColumn.visible(!tableColumn.visible());  
                 });  
             }
             ,
             error: function (xhr, ajaxOptions, thrownError) 
             {
                 alert(xhr.status);
                 alert(xhr.responseText);
                 alert(thrownError);
             }
        
         });  
  
     });  