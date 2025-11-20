using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace StudentDetails
{
    public partial class PersonForm : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlForm.Visible = false;
                LoadStates();
                LoadOccupations();
                LoadLanguages();
                //LoadPersonForEdit();
                LoadGrid();
                
            }
        }
        // Terms & Conditions Validation


        #region Load Data Methods

        void LoadStates()
        {
            ddlState.Items.Clear();
            ddlState.Items.Add("--Select State--");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT StateId, StateName FROM States WHERE IsActive=1", con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                ddlState.DataSource = dr;
                ddlState.DataTextField = "StateName";
                ddlState.DataValueField = "StateId";
                ddlState.DataBind();
            }
            ddlState.Items.Insert(0, new ListItem("--Select State--", "0"));
        }

        void LoadDistricts(int stateId)
        {
            ddlDistrict.Items.Clear();
            ddlDistrict.Items.Add("--Select District--");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT DistrictId, DistrictName FROM Districts WHERE StateId=@StateId AND IsActive=1", con);
                cmd.Parameters.AddWithValue("@StateId", stateId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                ddlDistrict.DataSource = dr;
                ddlDistrict.DataTextField = "DistrictName";
                ddlDistrict.DataValueField = "DistrictId";
                ddlDistrict.DataBind();
            }
            ddlDistrict.Items.Insert(0, new ListItem("--Select District--", "0"));
        }

        void LoadOccupations()
        {
            ddlOccupation.Items.Clear();
            ddlOccupation.Items.Add("--Select Occupation--");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT OccupationId, OccupationName FROM Occupations WHERE 1=1", con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                ddlOccupation.DataSource = dr;
                ddlOccupation.DataTextField = "OccupationName";
                ddlOccupation.DataValueField = "OccupationId";
                ddlOccupation.DataBind();
            }
            ddlOccupation.Items.Insert(0, new ListItem("--Select Occupation--", "0"));
        }

        void LoadLanguages()
        {
            chkLanguages.Items.Clear();
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT LanguageId, LanguageName FROM Languages WHERE IsActive=1", con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                chkLanguages.DataSource = dr;
                chkLanguages.DataTextField = "LanguageName";
                chkLanguages.DataValueField = "LanguageId";
                chkLanguages.DataBind();
            }
        }

        #endregion
        void LoadPersonForEdit(int personId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                btnBack.Visible = true;
                SqlCommand cmd = new SqlCommand("SELECT * FROM Persons WHERE PersonId=@PersonId", con);
                cmd.Parameters.AddWithValue("@PersonId", personId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtName.Text = dr["Name"].ToString();
                    txtAddress.Text = dr["Address"].ToString();
                    rbGender.SelectedValue = dr["Gender"].ToString();
                    txtDOB.Text = Convert.ToDateTime(dr["DateOfBirth"]).ToString("yyyy-MM-dd");
                    ddlMaritalStatus.SelectedValue = dr["MaritalStatus"].ToString();
                    txtSpouseName.Text = dr["SpouseName"].ToString();
                    divSpouse.Visible = ddlMaritalStatus.SelectedValue == "Married";
                    ddlState.SelectedValue = dr["StateId"].ToString();
                    LoadDistricts(Convert.ToInt32(dr["StateId"]));
                    ddlDistrict.SelectedValue = dr["DistrictId"].ToString();
                    ddlOccupation.SelectedValue = dr["OccupationId"].ToString();
                    divLicenseSection.Visible = OccupationRequiresLicense(Convert.ToInt32(ddlOccupation.SelectedValue));
                    rbHasLicense.SelectedValue = (bool)dr["HasLicense"] ? "Yes" : "No";
                    divLicenseNumber.Visible = rbHasLicense.SelectedValue == "Yes";
                    txtLicenseNumber.Text = dr["LicenseNumber"].ToString();
                }
            }

            // Load languages
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT LanguageId FROM PersonLanguages WHERE PersonId=@PersonId", con);
                cmd.Parameters.AddWithValue("@PersonId", personId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ListItem li = chkLanguages.Items.FindByValue(dr["LanguageId"].ToString());
                    if (li != null) li.Selected = true;
                }
            }

            // Calculate age
            txtDOB_TextChanged(null, null);
        }

        #region Events

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            int stateId = Convert.ToInt32(ddlState.SelectedValue);
            LoadDistricts(stateId);
        }

        protected void ddlMaritalStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            divSpouse.Visible = ddlMaritalStatus.SelectedValue == "Married";
        }

        protected void ddlOccupation_SelectedIndexChanged(object sender, EventArgs e)
        {
            divLicenseSection.Visible = OccupationRequiresLicense(Convert.ToInt32(ddlOccupation.SelectedValue));
        }

        protected void rbHasLicense_SelectedIndexChanged(object sender, EventArgs e)
        {
            divLicenseNumber.Visible = rbHasLicense.SelectedValue == "Yes";
        }

        protected void txtDOB_TextChanged(object sender, EventArgs e)
        {
            if (DateTime.TryParse(txtDOB.Text, out DateTime dob))
            {
                int age = DateTime.Now.Year - dob.Year;
                if (dob > DateTime.Now.AddYears(-age)) age--;
                lblAge.Text = age.ToString();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
            pnlForm.Visible = false;
            pnlList.Visible = true;

            btnBack.Visible = false; // hide back button when returning
            lblMessage.Text = "";    // clear any messages
            LoadGrid();
        }
        private void LoadPersonView(int personId)
        {
            pnlForm.Visible = false;
            pnlList.Visible = true;
            //pnlView.Visible = true; // panel for viewing details

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT p.PersonId, p.Name, p.DateOfBirth as DOB, 
                    DATEDIFF(YEAR,p.DateOfBirth,GETDATE()) as Age,
                    s.StateName, d.DistrictName, o.OccupationName,
                    STUFF((SELECT ',' + l.LanguageName 
                           FROM PersonLanguages pl
                           JOIN Languages l ON l.LanguageId=pl.LanguageId
                           WHERE pl.PersonId=p.PersonId
                           FOR XML PATH('')),1,1,'') AS Languages
                    FROM Persons p
                    LEFT JOIN States s ON s.StateId=p.StateId
                    LEFT JOIN Districts d ON d.DistrictId=p.DistrictId
                    LEFT JOIN Occupations o ON o.OccupationId=p.OccupationId
                    WHERE p.IsActive=1", con);

                cmd.Parameters.AddWithValue("@PersonId", personId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtName.Text = dr["Name"].ToString();
                    //txtAddress.Text = dr["Address"].ToString();
                    //rbGender.SelectedValue = dr["Gender"].ToString();
                    //txtDOB.Text = Convert.ToDateTime(dr["DateOfBirth"]).ToString("yyyy-MM-dd");
                    //ddlMaritalStatus.SelectedValue = dr["MaritalStatus"].ToString();
                    txtSpouseName.Text = dr["SpouseName"].ToString();
                    //divSpouse.Visible = ddlMaritalStatus.SelectedValue == "Married";
                    ddlState.SelectedValue = dr["StateId"].ToString();
                    LoadDistricts(Convert.ToInt32(dr["StateId"]));
                    ddlDistrict.SelectedValue = dr["DistrictId"].ToString();
                    ddlOccupation.SelectedValue = dr["OccupationId"].ToString();
                    divLicenseSection.Visible = OccupationRequiresLicense(Convert.ToInt32(ddlOccupation.SelectedValue));
                    rbHasLicense.SelectedValue = (bool)dr["HasLicense"] ? "Yes" : "No";
                    divLicenseNumber.Visible = rbHasLicense.SelectedValue == "Yes";
                    txtLicenseNumber.Text = dr["LicenseNumber"].ToString();
                   // fuProfilePhoto.Im = dr["ProfilePhoto"] != DBNull.Value ? dr["ProfilePhoto"].ToString() : "~/Images/default.png";
                }
            }
        }

        protected void gvPersons_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewRecord")
            {
                int personId = Convert.ToInt32(e.CommandArgument);
                LoadPersonView(personId);
            }
        }


        protected void btnAddNew_Click(object sender, EventArgs e)
        {
            pnlForm.Visible = true;
            btnBack.Visible = true;
            pnlList.Visible = false;
            btnSave.Visible = true;
            btnUpdate.Visible = false;
            ResetForm();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            int personId = InsertPerson();
            string profilePhotoPath = null;

            // 1. Handle file upload
            if (fuProfilePhoto.HasFile)
            {
                string fileExtension = Path.GetExtension(fuProfilePhoto.FileName).ToLower();
                string[] allowedExtensions = { ".jpg", ".png" };

                if (!allowedExtensions.Contains(fileExtension))
                {
                    lblMessage.Text = "Only .jpg or .png files are allowed.";
                    return;
                }

                if (fuProfilePhoto.PostedFile.ContentLength > 2 * 1024 * 1024)
                {
                    lblMessage.Text = "File size must be less than 2MB.";
                    return;
                }

                string fileName = Path.GetFileName(fuProfilePhoto.FileName);
                string savePath = Server.MapPath("~/Uploads/Profile/") + fileName;

                fuProfilePhoto.SaveAs(savePath);
                profilePhotoPath = "~/Uploads/Profile/" + fileName;
            }
            InsertPersonLanguages(personId);
            lblMessage.Text = "Saved Successfully";
            ResetForm();
            pnlForm.Visible = false;
            pnlList.Visible = true;
            LoadGrid();
        }

        protected void UpdatePerson(int personId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                DateTime dob;
                if (!DateTime.TryParseExact(txtDOB.Text.Trim(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out dob))
                {
                    lblMessage.Text = "Enter a valid Date of Birth (yyyy-MM-dd)";
                    return;
                }

                SqlCommand cmd = new SqlCommand(@"UPDATE Persons SET 
            Name=@Name,
            Address=@Address,
            Gender=@Gender,
            DateOfBirth=@DOB,
            MaritalStatus=@Marital,
            SpouseName=@Spouse,
            StateId=@State,
            DistrictId=@District,
            OccupationId=@Occupation,
            HasLicense=@HasLicense,
            LicenseNumber=@License
            WHERE PersonId=@PersonId", con);

                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                //string gender = rbGender.SelectedValue == "M" ? "Male" : "Female";
                cmd.Parameters.AddWithValue("@Gender", rbGender.SelectedValue);

                //cmd.Parameters.AddWithValue("@Gender", rbGender.SelectedValue);
                cmd.Parameters.AddWithValue("@DOB", dob);

                cmd.Parameters.AddWithValue("@Marital", ddlMaritalStatus.SelectedValue);
                cmd.Parameters.AddWithValue("@Spouse", txtSpouseName.Text);
                cmd.Parameters.AddWithValue("@State", ddlState.SelectedValue);
                cmd.Parameters.AddWithValue("@District", ddlDistrict.SelectedValue);
                cmd.Parameters.AddWithValue("@Occupation", ddlOccupation.SelectedValue);
                cmd.Parameters.AddWithValue("@HasLicense", rbHasLicense.SelectedValue == "Yes");
                cmd.Parameters.AddWithValue("@License", txtLicenseNumber.Text);
                cmd.Parameters.AddWithValue("@PersonId", personId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            if (!chkTerms.Checked)
            {
                lblMessage.Text = "You must agree to the Terms & Conditions.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }
        }
        protected void gvPersons_RowEditing(object sender, GridViewEditEventArgs e)
        {
            int personId = Convert.ToInt32(gvPersons.DataKeys[e.NewEditIndex].Value);
            hfPersonId.Value = personId.ToString();  // store for update
            LoadPersonForEdit(personId);

            pnlForm.Visible = true;
            pnlList.Visible = false;
            btnSave.Visible = false;
            btnUpdate.Visible = true;
        }

        #endregion

        #region CRUD Methods (simplified)

        int InsertPerson()
        {
            int newId = 0;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand(@"INSERT INTO Persons 
                    (Name, Address, Gender, DateOfBirth, MaritalStatus, SpouseName, StateId, DistrictId, OccupationId, HasLicense, LicenseNumber, IsActive)
                    VALUES
                    (@Name,@Address,@Gender,@DOB,@Marital,@Spouse,@State,@District,@Occupation,@HasLicense,@License,@IsActive);
                    SELECT SCOPE_IDENTITY();", con);

                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Gender", rbGender.SelectedValue);
                cmd.Parameters.AddWithValue("@DOB", DateTime.Parse(txtDOB.Text));
                cmd.Parameters.AddWithValue("@Marital", ddlMaritalStatus.SelectedValue);
                cmd.Parameters.AddWithValue("@Spouse", txtSpouseName.Text);
                cmd.Parameters.AddWithValue("@State", ddlState.SelectedValue);
                cmd.Parameters.AddWithValue("@District", ddlDistrict.SelectedValue);
                cmd.Parameters.AddWithValue("@Occupation", ddlOccupation.SelectedValue);
                cmd.Parameters.AddWithValue("@HasLicense", rbHasLicense.SelectedValue == "Yes");
                cmd.Parameters.AddWithValue("@License", txtLicenseNumber.Text);
                cmd.Parameters.AddWithValue("@IsActive", true);

                con.Open();
                newId = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return newId;

        }

        void InsertPersonLanguages(int personId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                foreach (ListItem li in chkLanguages.Items)
                {
                    if (li.Selected)
                    {
                        SqlCommand cmd = new SqlCommand("INSERT INTO PersonLanguages(PersonId,LanguageId) VALUES(@PersonId,@LanguageId)", con);
                        cmd.Parameters.AddWithValue("@PersonId", personId);
                        cmd.Parameters.AddWithValue("@LanguageId", li.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        void DeletePersonLanguages(int personId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM PersonLanguages WHERE PersonId=@PersonId", con);
                cmd.Parameters.AddWithValue("@PersonId", personId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        bool OccupationRequiresLicense(int occupationId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT RequiresLicense FROM Occupations WHERE OccupationId=@Occ", con);
                cmd.Parameters.AddWithValue("@Occ", occupationId);
                con.Open();
                return Convert.ToBoolean(cmd.ExecuteScalar());
            }
        }

        #endregion

        #region Grid Methods

        void LoadGrid()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT p.PersonId, p.Name, p.DateOfBirth as DOB, 
                    DATEDIFF(YEAR,p.DateOfBirth,GETDATE()) as Age,
                    s.StateName, d.DistrictName, o.OccupationName,
                    STUFF((SELECT ',' + l.LanguageName 
                           FROM PersonLanguages pl
                           JOIN Languages l ON l.LanguageId=pl.LanguageId
                           WHERE pl.PersonId=p.PersonId
                           FOR XML PATH('')),1,1,'') AS Languages
                    FROM Persons p
                    LEFT JOIN States s ON s.StateId=p.StateId
                    LEFT JOIN Districts d ON d.DistrictId=p.DistrictId
                    LEFT JOIN Occupations o ON o.OccupationId=p.OccupationId
                    WHERE p.IsActive=1", con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                gvPersons.DataSource = dr;
                gvPersons.DataBind();
            }
        }

        #endregion

        #region Reset Form

        void ResetForm()
        {
            txtName.Text = "";
            txtAddress.Text = "";
            rbGender.ClearSelection();
            txtDOB.Text = "";
            lblAge.Text = "";
            ddlMaritalStatus.SelectedIndex = 0;
            txtSpouseName.Text = "";
            divSpouse.Visible = false;
            ddlState.SelectedIndex = 0;
            ddlDistrict.Items.Clear();
            ddlDistrict.Items.Add("--Select District--");
            ddlOccupation.SelectedIndex = 0;
            divLicenseSection.Visible = false;
            rbHasLicense.ClearSelection();
            divLicenseNumber.Visible = false;
            txtLicenseNumber.Text = "";
            foreach (ListItem li in chkLanguages.Items) li.Selected = false;
            chkTerms.Checked = false;
        }

        #endregion

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)  // ensure validation passed
            {
                int personId = Convert.ToInt32(hfPersonId.Value);
                UpdatePerson(personId);       // call your update method
                UpdatePersonLanguages(personId); // update languages

                lblMessage.Text = "Record updated successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;

                ResetForm();   // optional: clear the form
                LoadGrid();    // reload GridView

                pnlForm.Visible = false;
                pnlList.Visible = true;
            }
        }
        void UpdatePersonLanguages(int personId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                // Delete existing
                SqlCommand cmdDelete = new SqlCommand("DELETE FROM PersonLanguages WHERE PersonId=@PersonId", con);
                cmdDelete.Parameters.AddWithValue("@PersonId", personId);
                cmdDelete.ExecuteNonQuery();

                // Insert selected languages
                foreach (ListItem li in chkLanguages.Items)
                {
                    if (li.Selected)
                    {
                        SqlCommand cmdInsert = new SqlCommand("INSERT INTO PersonLanguages(PersonId, LanguageId) VALUES(@PersonId, @LanguageId)", con);
                        cmdInsert.Parameters.AddWithValue("@PersonId", personId);
                        cmdInsert.Parameters.AddWithValue("@LanguageId", li.Value);
                        cmdInsert.ExecuteNonQuery();
                    }
                }
            }
        }

        protected void gvPersons_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            // Get the PersonId of the row being updated
            int personId = Convert.ToInt32(gvPersons.DataKeys[e.RowIndex].Value);

            // Retrieve new values from the GridView row
            //GridViewRow row = gvPersons.Rows[e.RowIndex];
            //string name = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
            //string address = ((TextBox)row.Cells[2].Controls[0]).Text.Trim();            
            // Add other fields as required (DOB, Gender, etc.)

            // Call your update method
            UpdatePerson(personId);

            // Exit edit mode
            gvPersons.EditIndex = -1;

            // Rebind GridView
            LoadGrid();

            lblMessage.Text = "Record updated successfully!";
            lblMessage.ForeColor = System.Drawing.Color.Green;
        }
        protected void gvPersons_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvPersons.EditIndex = -1;
            LoadGrid();
        }
        protected void gvPersons_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int personId = Convert.ToInt32(gvPersons.DataKeys[e.RowIndex].Value);

            // Optional: check age before delete
            DateTime dob;
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT DateOfBirth FROM Persons WHERE PersonId=@PersonId", con);
                cmd.Parameters.AddWithValue("@PersonId", personId);
                con.Open();
                dob = Convert.ToDateTime(cmd.ExecuteScalar());
            }

            int age = DateTime.Now.Year - dob.Year;
            if (dob > DateTime.Now.AddYears(-age)) age--;

            if (age >= 60)
            {
                lblMessage.Text = "Senior profiles cannot be deleted; you may only deactivate them.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                // Hard delete
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM PersonLanguages WHERE PersonId=@PersonId; DELETE FROM Persons WHERE PersonId=@PersonId;", con);
                    cmd.Parameters.AddWithValue("@PersonId", personId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMessage.Text = "Record deleted successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                LoadGrid(); // reload GridView
            }
        }

        //


        //
    }
}
