using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using PersonManagementSystem.DAL;
using PersonManagementSystem.Models;

namespace PersonManagementSystem
{
    public partial class Default : Page
    {
        private readonly MasterDAL _masterDal = new MasterDAL();
        private readonly PersonDAL _personDal = new PersonDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindMasters();
                BindGrid();
                ToggleSections();
                txtAge.Text = string.Empty;
                txtDob.Text = string.Empty;
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDistricts();
        }

        protected void ddlMaritalStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToggleSections();
        }

        protected void ddlOccupation_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToggleSections();
        }

        protected void rblHasLicense_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToggleSections();
        }

        protected void cvSpouseName_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = ddlMaritalStatus.SelectedValue != "Married" || !string.IsNullOrWhiteSpace(txtSpouseName.Text);
        }

        protected void cvLanguages_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = cblLanguages.Items.Cast<ListItem>().Any(item => item.Selected);
        }

        protected void cvHasLicense_ServerValidate(object source, ServerValidateEventArgs args)
        {
            var requiresLicense = OccupationRequiresLicense();
            args.IsValid = !requiresLicense || !string.IsNullOrWhiteSpace(rblHasLicense.SelectedValue);
        }

        protected void cvLicenseNumber_ServerValidate(object source, ServerValidateEventArgs args)
        {
            var requiresLicense = OccupationRequiresLicense();
            var hasLicense = string.Equals(rblHasLicense.SelectedValue, "true", StringComparison.OrdinalIgnoreCase);
            if (!requiresLicense)
            {
                args.IsValid = string.IsNullOrWhiteSpace(txtLicenseNumber.Text);
                return;
            }

            if (hasLicense)
            {
                args.IsValid = !string.IsNullOrWhiteSpace(txtLicenseNumber.Text);
                return;
            }

            args.IsValid = string.IsNullOrWhiteSpace(txtLicenseNumber.Text);
        }

        protected void cvTerms_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = chkTerms.Checked;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            HideMessage();

            Page.Validate("vgPerson");
            if (!Page.IsValid)
            {
                ShowError("Please fix the highlighted validation errors.");
                return;
            }

            DateTime dob;
            if (!DateTime.TryParse(txtDob.Text, out dob))
            {
                ShowError("Please select a valid date of birth.");
                return;
            }

            var age = PersonDAL.CalculateAge(dob);
            txtAge.Text = age.ToString();
            if (age < 18 || age > 90)
            {
                ShowError("Age must be between 18 and 90.");
                return;
            }

            if (!ValidateForeignKeys())
            {
                return;
            }

            if (_personDal.NameDobExists(txtName.Text, dob, GetEditingPersonId()))
            {
                ShowError("A person with the same Name and Date of Birth already exists.");
                return;
            }

            var selectedLanguageIds = GetSelectedLanguageIds();
            if (!selectedLanguageIds.Any())
            {
                ShowError("Select at least one language.");
                return;
            }

            var person = new Person
            {
                PersonId = GetEditingPersonId() ?? 0,
                Name = txtName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                StateId = int.Parse(ddlState.SelectedValue),
                DistrictId = int.Parse(ddlDistrict.SelectedValue),
                OccupationId = int.Parse(ddlOccupation.SelectedValue),
                HasLicense = string.Equals(rblHasLicense.SelectedValue, "true", StringComparison.OrdinalIgnoreCase),
                LicenseNumber = OccupationRequiresLicense() && string.Equals(rblHasLicense.SelectedValue, "true", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(txtLicenseNumber.Text) ? txtLicenseNumber.Text.Trim() : null,
                DateOfBirth = dob.Date,
                Gender = rblGender.SelectedValue,
                MaritalStatus = ddlMaritalStatus.SelectedValue,
                SpouseName = ddlMaritalStatus.SelectedValue == "Married" && !string.IsNullOrWhiteSpace(txtSpouseName.Text) ? txtSpouseName.Text.Trim() : null,
                ProfilePhoto = hfExistingPhoto.Value,
                TermsAccepted = chkTerms.Checked,
                IsActive = true
            };

            try
            {
                if (fuPhoto.HasFile)
                {
                    person.ProfilePhoto = SavePhoto(fuPhoto);
                }
                else if (string.IsNullOrWhiteSpace(person.ProfilePhoto))
                {
                    ShowError("Please upload a profile photo.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(person.ProfilePhoto))
                {
                    ShowError("Please upload a profile photo.");
                    return;
                }

                if (person.PersonId == 0)
                {
                    _personDal.Insert(person, selectedLanguageIds);
                    ShowSuccess("Record saved successfully.");
                }
                else
                {
                    _personDal.Update(person, selectedLanguageIds);
                    ShowSuccess("Record updated successfully.");
                }

                ResetForm();
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowError("Save failed: " + ex.Message);
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
            HideMessage();
        }

        protected void gvPersons_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPersons.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void gvPersons_Sorting(object sender, GridViewSortEventArgs e)
        {
            var table = GetSortedGrid();
            var view = table.DefaultView;
            view.Sort = e.SortExpression + " " + GetSortDirection(e.SortExpression);
            gvPersons.DataSource = view;
            gvPersons.DataBind();
        }

        protected void gvPersons_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EditRecord" && e.CommandName != "DeleteRecord")
            {
                return;
            }

            var rowIndex = Convert.ToInt32(e.CommandArgument);
            var personId = Convert.ToInt32(gvPersons.DataKeys[rowIndex].Value);

            if (e.CommandName == "EditRecord")
            {
                LoadPerson(personId);
                return;
            }

            try
            {
                _personDal.DeleteSmart(personId);
                ShowSuccess("Record deleted successfully.");
                ResetForm();
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void BindMasters()
        {
            BindStates();
            BindOccupations();
            BindLanguages();
            BindDistricts();
        }

        private void BindStates()
        {
            ddlState.DataSource = _masterDal.GetActiveStates();
            ddlState.DataTextField = "StateName";
            ddlState.DataValueField = "StateId";
            ddlState.DataBind();
            ddlState.Items.Insert(0, new ListItem("-- Select --", ""));
        }

        private void BindDistricts()
        {
            ddlDistrict.Items.Clear();
            int stateId;
            if (int.TryParse(ddlState.SelectedValue, out stateId))
            {
                ddlDistrict.DataSource = _masterDal.GetActiveDistrictsByState(stateId);
                ddlDistrict.DataTextField = "DistrictName";
                ddlDistrict.DataValueField = "DistrictId";
                ddlDistrict.DataBind();
            }
            ddlDistrict.Items.Insert(0, new ListItem("-- Select --", ""));
        }

        private void BindLanguages()
        {
            cblLanguages.DataSource = _masterDal.GetActiveLanguages();
            cblLanguages.DataTextField = "LanguageName";
            cblLanguages.DataValueField = "LanguageId";
            cblLanguages.DataBind();
        }

        private void BindOccupations()
        {
            ddlOccupation.DataSource = _masterDal.GetActiveOccupations();
            ddlOccupation.DataTextField = "OccupationName";
            ddlOccupation.DataValueField = "OccupationId";
            ddlOccupation.DataBind();
            ddlOccupation.Items.Insert(0, new ListItem("-- Select --", ""));
        }

        private void BindGrid()
        {
            gvPersons.DataSource = _personDal.GetPersonGrid();
            gvPersons.DataBind();
        }

        private DataTable GetSortedGrid()
        {
            return _personDal.GetPersonGrid();
        }

        private string GetSortDirection(string expression)
        {
            var key = "SortDirection_" + expression;
            var direction = ViewState[key] as string ?? "ASC";
            ViewState[key] = direction == "ASC" ? "DESC" : "ASC";
            return direction;
        }

        private void LoadPerson(int personId)
        {
            var person = _personDal.GetPersonById(personId);
            if (person == null)
            {
                ShowError("Record not found.");
                return;
            }

            BindMasters();
            hfPersonId.Value = person.PersonId.ToString();
            hfExistingPhoto.Value = person.ProfilePhoto;
            txtName.Text = person.Name;
            txtAddress.Text = person.Address;
            rblGender.SelectedValue = person.Gender;
            ddlMaritalStatus.SelectedValue = person.MaritalStatus;
            txtSpouseName.Text = person.SpouseName ?? string.Empty;
            ddlState.SelectedValue = person.StateId.ToString();
            BindDistricts();
            ddlDistrict.SelectedValue = person.DistrictId.ToString();
            ddlOccupation.SelectedValue = person.OccupationId.ToString();
            rblHasLicense.SelectedValue = person.HasLicense.ToString().ToLowerInvariant();
            txtLicenseNumber.Text = person.LicenseNumber ?? string.Empty;
            txtDob.Text = person.DateOfBirth.ToString("yyyy-MM-dd");
            txtAge.Text = PersonDAL.CalculateAge(person.DateOfBirth).ToString();
            litPhotoPath.Text = string.IsNullOrWhiteSpace(person.ProfilePhoto) ? string.Empty : "Current file: " + person.ProfilePhoto;

            var selectedLanguageIds = new HashSet<int>(_personDal.GetLanguageIdsByPersonId(person.PersonId));
            foreach (ListItem item in cblLanguages.Items)
            {
                item.Selected = selectedLanguageIds.Contains(int.Parse(item.Value));
            }

            chkTerms.Checked = false;
            btnSave.Text = "Update";
            ShowSuccess("Record loaded for editing.");
            ToggleSections();
        }

        private bool ValidateForeignKeys()
        {
            var stateId = int.Parse(ddlState.SelectedValue);
            var districtId = int.Parse(ddlDistrict.SelectedValue);
            var occupationId = int.Parse(ddlOccupation.SelectedValue);

            if (!_masterDal.StateExists(stateId))
            {
                ShowError("Selected state is invalid.");
                return false;
            }

            if (!_masterDal.DistrictExistsForState(districtId, stateId))
            {
                ShowError("Selected district does not belong to the selected state.");
                return false;
            }

            if (!_masterDal.OccupationExists(occupationId))
            {
                ShowError("Selected occupation is invalid.");
                return false;
            }

            foreach (var languageId in GetSelectedLanguageIds())
            {
                if (!_masterDal.LanguageExists(languageId))
                {
                    ShowError("One or more selected languages are invalid.");
                    return false;
                }
            }

            return true;
        }

        private bool OccupationRequiresLicense()
        {
            int occupationId;
            if (!int.TryParse(ddlOccupation.SelectedValue, out occupationId))
            {
                return false;
            }

            return _masterDal.OccupationRequiresLicense(occupationId);
        }

        private void ToggleSections()
        {
            spouseSection.Style["display"] = ddlMaritalStatus.SelectedValue == "Married" ? "block" : "none";

            var requiresLicense = OccupationRequiresLicense();
            licenseQuestionSection.Style["display"] = requiresLicense ? "block" : "none";
            licenseNumberSection.Style["display"] = requiresLicense && string.Equals(rblHasLicense.SelectedValue, "true", StringComparison.OrdinalIgnoreCase) ? "block" : "none";
        }

        private IEnumerable<int> GetSelectedLanguageIds()
        {
            return cblLanguages.Items.Cast<ListItem>()
                .Where(item => item.Selected)
                .Select(item => int.Parse(item.Value));
        }

        private int? GetEditingPersonId()
        {
            int id;
            if (int.TryParse(hfPersonId.Value, out id) && id > 0)
            {
                return id;
            }

            return null;
        }

        private string SavePhoto(FileUpload upload)
        {
            var extension = Path.GetExtension(upload.FileName).ToLowerInvariant();
            if (extension != ".jpg" && extension != ".png")
            {
                throw new InvalidOperationException("Only .jpg and .png files are allowed.");
            }

            if (upload.PostedFile.ContentLength > 2 * 1024 * 1024)
            {
                throw new InvalidOperationException("Profile photo must be 2 MB or smaller.");
            }

            var folder = Server.MapPath("~/Uploads/Profile/");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            var fileName = Guid.NewGuid().ToString("N") + extension;
            var physicalPath = Path.Combine(folder, fileName);
            upload.SaveAs(physicalPath);
            return "~/Uploads/Profile/" + fileName;
        }

        private void ResetForm()
        {
            hfPersonId.Value = string.Empty;
            hfExistingPhoto.Value = string.Empty;
            txtName.Text = string.Empty;
            txtAddress.Text = string.Empty;
            rblGender.ClearSelection();
            ddlMaritalStatus.ClearSelection();
            txtSpouseName.Text = string.Empty;
            ddlState.ClearSelection();
            BindDistricts();
            cblLanguages.ClearSelection();
            ddlOccupation.ClearSelection();
            rblHasLicense.ClearSelection();
            txtLicenseNumber.Text = string.Empty;
            txtDob.Text = string.Empty;
            txtAge.Text = string.Empty;
            chkTerms.Checked = false;
            litPhotoPath.Text = string.Empty;
            btnSave.Text = "Save";
            ToggleSections();
        }

        private void ShowSuccess(string message)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "msg success";
            lblMessage.Visible = true;
        }

        private void ShowError(string message)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "msg error";
            lblMessage.Visible = true;
        }

        private void HideMessage()
        {
            lblMessage.Text = string.Empty;
            lblMessage.Visible = false;
        }
    }
}
