<%@ Page Language="C#" Title="Job Status and Duration" ClientIDMode="Static" EnableEventValidation="false" MasterPageFile="~/Site.Master"  AutoEventWireup="true" CodeBehind="JobStatus.aspx.cs" Inherits="PayrollManager.JobStatus" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 
    <div class="content-wrapper" > 

        <div class="row" style="position:relative; left:5%">
            <div class="col-sm-8" style="position:relative; float:right">
                         <h2 style="text-align:center"><%=Page.Title %></h2>

            </div>
        </div>
        <br />


       

                     <div class="row" style="position:relative; margin-top:1%; left:1%">
        <div class="col-sm-3">
              <label for="txtjobstatus" style="float:right">Job Status:</label>
        </div>
       <div class="col-sm-3">
            <input type="text" id="txtjobstatus" class="form-control" runat="server"   />
       </div>

        <div class="col-sm-3">
      </div>
      <div class="col-sm-3">
            
      </div>

         </div>

            

  <div class="row" style="position:relative; margin-top:1%; left:1%">
      <div class="col-sm-3">
           <label for="txtduration" style="float:right">Duration in Months:</label>
      </div>
      <div class="col-sm-3">
            <input type="number" id="txtduration" class="form-control" runat="server"     />
                    
      </div>

       <div class="col-sm-3">
      </div>


      <div class="col-sm-3">
            
      </div>


     
  </div>
         
     

      <div class="row" style="position:relative; margin-top:1%; left:1%">
          <div class="col-sm-3">
           

            
    

          </div>

         <div class="col-sm-3">
             <asp:Button ID="btnsave" Text="Save" CssClass="btn  btn-primary" runat="server" OnClick="btnsave_Click"  />


             </div>
       </div>
     
     



   




       <div class ="row" style="position:relative; margin-top:1%; left:10%" >
      
                <table id="table"  class="table  table-hover  table-striped" >
                                        <thead>
                                            <tr>
                                               
                                               <th>Job Status</th>
                                                <th>Duration in Months</th>
                                              <th >#</th>
                                          <th>#</th>
                                            </tr>
                                        </thead>
										<tbody style="width:100%"></tbody>
                                        
                                    </table>
         
          </div>


      
     
   
     
      <asp:HiddenField runat="server" ClientIDMode="Static" ID="action" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="jobstatusid" />
         <asp:HiddenField runat="server" ClientIDMode="Static" ID="companyid" />
 
   </div> 

     <script type="text/javascript">

         function GetAnnBasicPay() {
             

             var Consol = parseFloat(document.getElementById("txtannualbasic").value);
                                            
             var annualpay = parseFloat((Consol / 12));

             document.getElementById("txtconsol").value = annualpay;


         }
     </script>

    <script src="Scripts/jquery-1.11.3.min.js"></script>
    <script src="Scripts/JobStatusDuration.js"></script>
    
    <link href="https://cdn.datatables.net/1.11.4/css/jquery.dataTables.min.css" rel="stylesheet" />
   <link href="https://cdn.datatables.net/buttons/2.2.2/css/buttons.dataTables.min.css" rel="stylesheet" />
      

  <script src="https://code.jquery.com/jquery-3.5.1.js"></script>
 <script src="https://cdn.datatables.net/1.11.4/js/jquery.dataTables.min.js"></script>
 <script src="https://cdn.datatables.net/buttons/2.2.2/js/dataTables.buttons.min.js"></script>
 <script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
 <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js"></script>
 <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js"></script>
 <script src="https://cdn.datatables.net/buttons/2.2.2/js/buttons.html5.min.js"></script>
 <script src="https://cdn.datatables.net/buttons/2.2.2/js/buttons.print.min.js"></script>

    
</asp:Content>