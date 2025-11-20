<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PersonForm.aspx.cs" Inherits="StudentDetails.PersonForm" %>

<%--<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PersonForm.aspx.cs" Inherits="WebFormsDemo.PersonForm" %>--%>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Person Form</title>
    <style>
        /* Panel Styling */
        #pnlList {
            padding: 20px;
            border: 1px solid #ddd;
            border-radius: 8px;
            background-color: #f9f9f9;
            max-width: 1000px;
            margin: auto;
            box-shadow: 0 0 10px rgba(0,0,0,0.1);
        }

            /* Button Styling */
            #pnlList .btn {
                background-color: #007bff;
                color: white;
                border: none;
                padding: 8px 16px;
                border-radius: 5px;
                cursor: pointer;
                font-size: 14px;
                transition: 0.3s;
            }

                #pnlList .btn:hover {
                    background-color: #0056b3;
                }

        /* GridView Table Styling */
        #gvPersons {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
            font-family: Arial, sans-serif;
        }

            #gvPersons th, #gvPersons td {
                padding: 10px;
                border: 1px solid #ddd;
                text-align: left;
            }

            #gvPersons th {
                background-color: #007bff;
                color: white;
                font-weight: bold;
            }

            /* Alternating row colors */
            #gvPersons tr:nth-child(even) {
                background-color: #f2f2f2;
            }

            /* Hover effect */
            #gvPersons tr:hover {
                background-color: #d1e7fd;
            }

        /* Edit/Delete buttons inside GridView */
        .gv-command-button {
            background-color: #28a745;
            color: white;
            border: none;
            padding: 5px 10px;
            margin: 2px;
            border-radius: 4px;
            cursor: pointer;
            font-size: 13px;
        }

            .gv-command-button.delete {
                background-color: #dc3545;
            }

            .gv-command-button:hover {
                opacity: 0.8;
            }

        #pnlForm {
            max-width: 700px;
            max-height: auto;
            margin: 30px auto;
            padding: 30px 35px;
            border: 1px solid #ddd;
            border-radius: 12px;
            background-color: #fff;
            box-shadow: 0 8px 20px rgba(0,0,0,0.1);
            font-family: "Segoe UI", Tahoma, Geneva, Verdana, sans-serif;
            color: #333;
        }

            /* Headings */
            #pnlForm h2 {
                text-align: center;
                color: #007bff;
                font-weight: 700;
                font-size: 26px;
                margin-bottom: 30px;
            }

        /* Each form group (label + control) */
        .form-group {
            margin-bottom: 18px;
            display: flex;
            flex-direction: column;
        }

        /* Labels */
        #pnlForm label {
            font-weight: 600;
            margin-bottom: 6px;
            font-size: 15px;
        }

        /* Inputs, selects, textareas */
        #pnlForm input[type="text"],
        #pnlForm input[type="file"],
        #pnlForm select,
        #pnlForm textarea,
        #pnlForm input[type="date"] {
            width: 100%;
            height: 100%;
            padding: 10px 12px;
            font-size: 14px;
            border: 1px solid #ccc;
            border-radius: 7px;
            box-sizing: border-box;
            transition: border-color 0.3s ease;
        }

            #pnlForm input[type="text"]:focus,
            #pnlForm select:focus,
            #pnlForm textarea:focus,
            #pnlForm input[type="date"]:focus {
                border-color: #007bff;
                outline: none;
                box-shadow: 0 0 8px rgba(0,123,255,0.25);
            }

        /* Radio buttons & their labels in one line */
        .radio-group {
            display: flex;
            gap: 24px;
            align-items: center;
            margin-top: 6px;
        }

            .radio-group label {
                font-weight: 600;
                display: flex;
                align-items: center;
                gap: 6px;
                cursor: pointer;
            }

            .radio-group input[type="radio"] {
                margin: 0;
                cursor: pointer;
            }

        /* Dropdowns */
        #pnlForm select {
            cursor: pointer;
        }

        /* Buttons */
        #pnlForm .btn {
            padding: 11px 26px;
            background-color: #007bff;
            border: none;
            border-radius: 8px;
            color: white;
            font-size: 15px;
            font-weight: 600;
            cursor: pointer;
            margin-top: 20px;
            transition: background-color 0.3s ease;
        }

            #pnlForm .btn:hover {
                background-color: #0056b3;
            }

        /* Back button */
        #pnlForm .btn-back {
            background-color: #6c757d;
            margin-left: 12px;
        }

            #pnlForm .btn-back:hover {
                background-color: #5a6268;
            }

        /* Validation & messages */
        #pnlForm .validation-summary,
        #pnlForm .error-message {
            color: #d9534f;
            margin-top: 12px;
            font-weight: 600;
        }

        #pnlForm .success-message {
            color: #28a745;
            margin-top: 12px;
            font-weight: 600;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        <div>
            <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>

            <!-- Form Panel -->
            <asp:Panel ID="pnlForm" runat="server" Visible="true">
                <asp:HiddenField ID="hfPersonId" runat="server" />

                <h2>Personal Details</h2>

                <div class="form-group">
                    <label for="txtName">Name:</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
                </div>

                <div class="form-group">
                    <label for="txtAddress">Address:</label>
                    <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control" />
                </div>

                <div class="form-group">
                    <label>
                        Gender:                    
                        <asp:RadioButtonList ID="rbGender" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                            <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                        </asp:RadioButtonList></label><br />

                </div>
                <div class="form-group">
                    <label for="txtDOB">DOB:</label>
                    <asp:TextBox ID="txtDOB" runat="server" TextMode="Date" AutoPostBack="true" OnTextChanged="txtDOB_TextChanged" CssClass="form-control"></asp:TextBox>
                    Age:<asp:Label ID="lblAge" runat="server" CssClass="form-control"></asp:Label><br />
                </div>

                <div class="form-group">
                    <label for="ddlMaritalStatus">Marital Status:</label>
                    <asp:DropDownList ID="ddlMaritalStatus" runat="server" CssClass="form-control" RepeatDirection="Horizontal">
                        <asp:ListItem Text="Single" Value="Single" />
                        <asp:ListItem Text="Married" Value="Married" />
                        <asp:ListItem Text="Widowed" Value="Widowed" />
                    </asp:DropDownList>
                </div>
                <div id="divSpouse" runat="server" class="hidden">
                    Spouse Name:
                    <asp:TextBox ID="txtSpouseName" runat="server" CssClass="form-control"></asp:TextBox><br />
                </div>
                <h2>Location</h2>
                State:
 <asp:DropDownList ID="ddlState" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlState_SelectedIndexChanged"></asp:DropDownList><br />
                District:
 <asp:DropDownList ID="ddlDistrict" runat="server"></asp:DropDownList><br />

                <h2>Languages</h2>
                <asp:CheckBoxList ID="chkLanguages" runat="server" CssClass="form-control" RepeatDirection="Horizontal"></asp:CheckBoxList><br />

                <h2>Occupation</h2>
                Occupation:
 <asp:DropDownList ID="ddlOccupation" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlOccupation_SelectedIndexChanged"></asp:DropDownList><br />
                <div id="divLicenseSection" runat="server" class="hidden">
                    Has License?
 <asp:RadioButtonList ID="rbHasLicense" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rbHasLicense_SelectedIndexChanged">
     <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
     <asp:ListItem Text="No" Value="No"></asp:ListItem>
 </asp:RadioButtonList><br />
                    <div id="divLicenseNumber" runat="server" class="hidden">
                        License Number:
         <asp:TextBox ID="txtLicenseNumber" runat="server"></asp:TextBox><br />
                    </div>
                </div>

                <h2>Profile Photo</h2>
                <asp:FileUpload ID="fuProfilePhoto" runat="server" CssClass="form-control" /><br />

                <asp:CheckBox ID="chkTerms" runat="server" Text="I accept Terms & Conditions" CssClass="form-control" ValidateRequestMode="Enabled" /><br />



                <%--<h2>Personal Details</h2>
                Name:
                <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox><br />
                Address:
                <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control"></asp:TextBox><br />
                Gender:
            <asp:RadioButtonList ID="rbGender" runat="server">
                <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
            </asp:RadioButtonList><br />
                DOB:
                <asp:TextBox ID="txtDOB" runat="server" AutoPostBack="true" OnTextChanged="txtDOB_TextChanged" CssClass="calendar"></asp:TextBox>
                Age:
                <asp:Label ID="lblAge" runat="server" CssClass="form-control"></asp:Label><br />
                Marital Status:
            <asp:DropDownList ID="ddlMaritalStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlMaritalStatus_SelectedIndexChanged">
                <asp:ListItem Text="Single" Value="Single"></asp:ListItem>
                <asp:ListItem Text="Married" Value="Married"></asp:ListItem>
                <asp:ListItem Text="Widowed" Value="Widowed"></asp:ListItem>
            </asp:DropDownList><br />
                <div id="divSpouse" runat="server" class="hidden">
                    Spouse Name:
                    <asp:TextBox ID="txtSpouseName" runat="server" CssClass="form-control"></asp:TextBox><br />
                </div>

                <h2>Location</h2>
                State:
                <asp:DropDownList ID="ddlState" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlState_SelectedIndexChanged"></asp:DropDownList><br />
                District:
                <asp:DropDownList ID="ddlDistrict" runat="server"></asp:DropDownList><br />

                <h2>Languages</h2>
                <asp:CheckBoxList ID="chkLanguages" runat="server"></asp:CheckBoxList><br />

                <h2>Occupation</h2>
                Occupation:
                <asp:DropDownList ID="ddlOccupation" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlOccupation_SelectedIndexChanged"></asp:DropDownList><br />
                <div id="divLicenseSection" runat="server" class="hidden">
                    Has License?
                <asp:RadioButtonList ID="rbHasLicense" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rbHasLicense_SelectedIndexChanged">
                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                </asp:RadioButtonList><br />
                    <div id="divLicenseNumber" runat="server" class="hidden">
                        License Number:
                        <asp:TextBox ID="txtLicenseNumber" runat="server"></asp:TextBox><br />
                    </div>
                </div>

                <h2>Profile Photo</h2>
                <asp:FileUpload ID="fuPhoto" runat="server" /><br />

                <asp:CheckBox ID="chkTerms" runat="server" Text="I accept Terms & Conditions" /> --%>

                <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" CssClass="btn" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" Visible="false" CssClass="btn" />
                <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CssClass="btn" />
                <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn"
                    OnClick="btnBack_Click" Visible="false" />

            </asp:Panel>

            <!-- Grid Panel -->
            <asp:Panel ID="pnlList" runat="server" Visible="true">
                <asp:Button ID="btnAddNew" runat="server" Text="Add New" CssClass="btn" OnClick="btnAddNew_Click" /><br />
                <br />
                <asp:GridView ID="gvPersons" runat="server" AutoGenerateColumns="False" OnRowEditing="gvPersons_RowEditing"
                    OnRowDeleting="gvPersons_RowDeleting" OnRowView="gvPersons_RowViewing" OnRowUpdating="gvPersons_RowUpdating" OnRowCommand="gvPersons_RowCommand" OnRowCancelingEdit="gvPersons_RowCancelingEdit" DataKeyNames="PersonId">
                    <Columns>
                        <asp:BoundField DataField="Name" HeaderText="Name" />
                        <asp:BoundField DataField="Age" HeaderText="Age" />
                        <asp:BoundField DataField="DOB" HeaderText="DOB" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="StateName" HeaderText="State" />
                        <asp:BoundField DataField="DistrictName" HeaderText="District" />
                        <asp:BoundField DataField="OccupationName" HeaderText="Occupation" />
                        <asp:BoundField DataField="Languages" HeaderText="Languages" />
                        <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
                        <%--<asp:CommandField ShowViewButton ="True" />--%>
                       <%-- <asp:TemplateField HeaderText="View">
                            <ItemTemplate>
                                <asp:Button ID="btnView" runat="server" Text="View"
                                    CommandName="ViewRecord"
                                    CommandArgument='<%# Eval("PersonId") %>'
                                    CssClass="gv-command-button" />
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                    </Columns>
                </asp:GridView>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
