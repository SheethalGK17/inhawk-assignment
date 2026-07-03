<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="PersonManagementSystem.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>ASP.NET Web Forms Assignment</title>
    <style>
        :root {
            --bg: #edf2fb;
            --card: rgba(255, 255, 255, 0.92);
            --ink: #13233f;
            --muted: #60708b;
            --line: #d7dfec;
            --brand: #2457d6;
            --brand2: #0f1a33;
            --brand3: #4f7cf0;
            --ok: #0f766e;
            --bad: #c24141;
        }
        * { box-sizing: border-box; }
        body {
            font-family: "Segoe UI", "Trebuchet MS", Arial, sans-serif;
            background:
                radial-gradient(circle at top left, rgba(36, 87, 214, 0.12), transparent 28%),
                radial-gradient(circle at top right, rgba(15, 26, 51, 0.08), transparent 26%),
                linear-gradient(180deg, #f9fbff 0%, var(--bg) 100%);
            margin: 0;
            color: var(--ink);
        }
        .page { max-width: 1240px; margin: 0 auto; padding: 26px 18px 44px; }
        .hero {
            background: linear-gradient(135deg, #07142c 0%, #17346f 55%, #2f62c9 100%);
            color: #fff;
            padding: 30px 32px;
            border-radius: 26px;
            box-shadow: 0 24px 60px rgba(11, 18, 32, 0.16);
            position: relative;
            overflow: hidden;
            animation: heroIn 700ms ease-out both;
        }
        .hero::after {
            content: "";
            position: absolute;
            inset: auto -40px -55px auto;
            width: 180px;
            height: 180px;
            border-radius: 50%;
            background: rgba(255, 255, 255, 0.10);
            filter: blur(2px);
        }
        .hero h1 { margin: 0 0 8px; font-size: 30px; letter-spacing: -0.4px; }
        .hero p { margin: 0; opacity: 0.92; font-size: 15px; }
        .hero .meta {
            display: inline-flex;
            gap: 8px;
            margin-top: 14px;
            flex-wrap: wrap;
        }
        .hero .badge {
            display: inline-flex;
            align-items: center;
            padding: 7px 12px;
            border-radius: 999px;
            background: rgba(255,255,255,0.12);
            border: 1px solid rgba(255,255,255,0.16);
            font-size: 12px;
            letter-spacing: 0.2px;
            animation: badgePulse 4s ease-in-out infinite;
        }
        .panel {
            background: var(--card);
            backdrop-filter: blur(10px);
            border: 1px solid rgba(255,255,255,0.7);
            border-radius: 24px;
            padding: 22px;
            margin-top: 18px;
            box-shadow: 0 14px 40px rgba(16, 33, 61, 0.08);
            animation: panelRise 650ms ease-out both;
            animation-delay: 110ms;
        }
        .section-title {
            font-size: 18px;
            margin: 0 0 16px;
            color: var(--brand2);
            position: relative;
            padding-left: 12px;
        }
        .section-title::before {
            content: "";
            position: absolute;
            left: 0;
            top: 3px;
            bottom: 3px;
            width: 4px;
            border-radius: 999px;
            background: linear-gradient(180deg, var(--brand), #6b8ef5);
            animation: barGlow 2.8s ease-in-out infinite;
        }
        .grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 16px 18px; }
        .detail-columns {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 16px 18px;
        }
        .stack {
            display: flex;
            flex-direction: column;
            gap: 16px;
        }
        .field label { display: block; font-weight: 700; margin-bottom: 8px; color: var(--ink); font-size: 15px; }
        .field input[type=text], .field input[type=date], .field select, .field textarea {
            width: 100%;
            box-sizing: border-box;
            padding: 12px 14px;
            border: 1px solid var(--line);
            border-radius: 15px;
            background: #fff;
            color: var(--ink);
            outline: none;
            transition: border-color .2s ease, box-shadow .2s ease, transform .2s ease;
        }
        .field input[type=text]:focus, .field input[type=date]:focus, .field select:focus, .field textarea:focus {
            border-color: rgba(36, 87, 214, 0.65);
            box-shadow: 0 0 0 4px rgba(36, 87, 214, 0.10);
            transform: translateY(-1px);
        }
        .field textarea { min-height: 96px; resize: vertical; }
        .field .small { display: inline-block; margin-top: 6px; font-size: 12px; color: var(--muted); line-height: 1.4; }
        .choice-list {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
        }
        .choice-list > span {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 10px 14px;
            border: 1px solid var(--line);
            border-radius: 999px;
            background: linear-gradient(180deg, #ffffff, #f8fbff);
            box-shadow: 0 6px 16px rgba(16, 33, 61, 0.04);
            transition: transform .18s ease, box-shadow .18s ease, border-color .18s ease;
        }
        .choice-list > span:hover {
            transform: translateY(-1px);
            border-color: rgba(36, 87, 214, 0.28);
            box-shadow: 0 10px 20px rgba(16, 33, 61, 0.08);
        }
        .choice-list input { margin: 0; }
        .actions { display: flex; gap: 10px; flex-wrap: wrap; margin-top: 10px; }
        .btn {
            border: 0;
            padding: 12px 18px;
            border-radius: 14px;
            cursor: pointer;
            font-weight: 700;
            transition: transform .18s ease, box-shadow .18s ease, opacity .18s ease;
        }
        .btn:hover { transform: translateY(-2px) scale(1.01); box-shadow: 0 12px 18px rgba(16,33,61,0.12); }
        .btn-primary { background: linear-gradient(135deg, #1f56db, #3d74e8); color: #fff; }
        .btn-secondary { background: #e9effb; color: var(--brand2); }
        .msg {
            display: block;
            padding: 14px 16px;
            border-radius: 14px;
            margin: 18px 0 0;
            border: 1px solid transparent;
        }
        .success { background: #e7f9f2; color: var(--ok); border-color: #bdebdc; }
        .error { background: #fff1f1; color: var(--bad); border-color: #f7c2c2; }
        .hidden { display: none; }
        .validator { color: var(--bad); font-size: 12px; display: block; margin-top: 6px; }
        .table-wrap { overflow-x: auto; }
        .gridview {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            overflow: hidden;
            border-radius: 18px;
            border: 1px solid var(--line);
            background: #fff;
        }
        .gridview th {
            background: linear-gradient(180deg, #15316c 0%, #1f4ba6 100%);
            color: #fff;
            font-weight: 700;
            text-align: left;
            padding: 14px 12px;
            white-space: nowrap;
        }
        .gridview td {
            padding: 13px 12px;
            border-top: 1px solid #edf1f8;
            vertical-align: top;
        }
        .gridview tr:nth-child(even) td { background: #fbfcff; }
        .gridview tr:hover td { background: #f3f7ff; }
        .gridview a {
            color: var(--brand);
            font-weight: 700;
            text-decoration: none;
            transition: color .16s ease, transform .16s ease;
        }
        .gridview a:hover {
            color: var(--brand3);
            transform: translateY(-1px);
        }
        .photo-preview { margin-top: 8px; font-size: 12px; color: var(--muted); }
        @keyframes heroIn {
            from { opacity: 0; transform: translateY(-14px) scale(0.99); }
            to { opacity: 1; transform: translateY(0) scale(1); }
        }
        @keyframes panelRise {
            from { opacity: 0; transform: translateY(18px); }
            to { opacity: 1; transform: translateY(0); }
        }
        @keyframes badgePulse {
            0%, 100% { transform: translateY(0); }
            50% { transform: translateY(-1px); }
        }
        @keyframes barGlow {
            0%, 100% { box-shadow: 0 0 0 rgba(36, 87, 214, 0); opacity: 1; }
            50% { box-shadow: 0 0 14px rgba(36, 87, 214, 0.25); opacity: 0.92; }
        }
        @media (max-width: 760px) {
            .grid { grid-template-columns: 1fr; }
            .detail-columns { grid-template-columns: 1fr; }
            .hero { padding: 22px; }
            .page { padding: 18px 12px 34px; }
            .panel { animation-delay: 0ms !important; }
        }
    </style>
    <script src="Scripts/site.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="page">
            <div class="hero">
                <h1>Person Registration and Management</h1>
                <div class="meta">
                    <span class="badge">Personal Details</span>
                    <span class="badge">Location</span>
                    <span class="badge">Languages</span>
                    <span class="badge">Occupation</span>
                    <span class="badge">GridView</span>
                </div>
            </div>

            <asp:Label ID="lblMessage" runat="server" CssClass="msg hidden" />

            <asp:HiddenField ID="hfPersonId" runat="server" />
            <asp:HiddenField ID="hfExistingPhoto" runat="server" />

            <div class="panel">
                <h2 class="section-title">Personal Details</h2>
                <div class="detail-columns">
                    <div class="stack">
                        <div class="field">
                            <label for="txtName">Name</label>
                            <asp:TextBox ID="txtName" runat="server" />
                            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" CssClass="validator" ErrorMessage="Name is required." Display="Dynamic" ValidationGroup="vgPerson" />
                        </div>
                        <div class="field">
                            <label>Gender</label>
                            <asp:RadioButtonList ID="rblGender" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="choice-list">
                                <asp:ListItem Text="Male" Value="Male" />
                                <asp:ListItem Text="Female" Value="Female" />
                                <asp:ListItem Text="Other" Value="Other" />
                            </asp:RadioButtonList>
                            <asp:RequiredFieldValidator ID="rfvGender" runat="server" ControlToValidate="rblGender" CssClass="validator" ErrorMessage="Gender is required." Display="Dynamic" ValidationGroup="vgPerson" />
                        </div>
                        <div class="field">
                            <label>Age</label>
                            <asp:TextBox ID="txtAge" runat="server" ReadOnly="true" />
                            <span class="small">Automatically calculated from date of birth.</span>
                        </div>
                        <div class="field">
                            <label>Marital Status</label>
                            <asp:DropDownList ID="ddlMaritalStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlMaritalStatus_SelectedIndexChanged">
                                <asp:ListItem Text="-- Select --" Value="" />
                                <asp:ListItem Text="Single" Value="Single" />
                                <asp:ListItem Text="Married" Value="Married" />
                                <asp:ListItem Text="Widowed" Value="Widowed" />
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvMaritalStatus" runat="server" ControlToValidate="ddlMaritalStatus" InitialValue="" CssClass="validator" ErrorMessage="Marital status is required." Display="Dynamic" ValidationGroup="vgPerson" />
                        </div>
                        <div class="field" id="spouseSection" runat="server">
                            <label>Spouse Name</label>
                            <asp:TextBox ID="txtSpouseName" runat="server" />
                            <asp:CustomValidator ID="cvSpouseName" runat="server" CssClass="validator" ErrorMessage="Spouse name is required when marital status is Married." OnServerValidate="cvSpouseName_ServerValidate" Display="Dynamic" ValidationGroup="vgPerson" />
                        </div>
                    </div>
                    <div class="stack">
                        <div class="field">
                            <label for="txtAddress">Address</label>
                            <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" />
                            <asp:RequiredFieldValidator ID="rfvAddress" runat="server" ControlToValidate="txtAddress" CssClass="validator" ErrorMessage="Address is required." Display="Dynamic" ValidationGroup="vgPerson" />
                            <asp:RegularExpressionValidator ID="revAddress" runat="server" ControlToValidate="txtAddress" CssClass="validator" ErrorMessage="Address can contain only letters, numbers, spaces and basic punctuation." ValidationExpression="^[A-Za-z0-9\s,./#()-]{10,}$" Display="Dynamic" ValidationGroup="vgPerson" />
                        </div>
                        <div class="field">
                            <label>Date of Birth</label>
                            <asp:TextBox ID="txtDob" runat="server" TextMode="Date" />
                            <span class="small">Use the date picker to choose month and year easily.</span>
                            <asp:RequiredFieldValidator ID="rfvDob" runat="server" ControlToValidate="txtDob" CssClass="validator" ErrorMessage="Date of birth is required." Display="Dynamic" ValidationGroup="vgPerson" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="panel">
                <h2 class="section-title">Location Section</h2>
                <div class="grid">
                    <div class="field">
                        <label>State</label>
                        <asp:DropDownList ID="ddlState" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" />
                        <asp:RequiredFieldValidator ID="rfvState" runat="server" ControlToValidate="ddlState" InitialValue="" CssClass="validator" ErrorMessage="State is required." Display="Dynamic" ValidationGroup="vgPerson" />
                    </div>
                    <div class="field">
                        <label>District</label>
                        <asp:DropDownList ID="ddlDistrict" runat="server" />
                        <asp:RequiredFieldValidator ID="rfvDistrict" runat="server" ControlToValidate="ddlDistrict" InitialValue="" CssClass="validator" ErrorMessage="District is required." Display="Dynamic" ValidationGroup="vgPerson" />
                    </div>
                </div>
            </div>

            <div class="panel">
                <h2 class="section-title">Languages Section</h2>
                <asp:CheckBoxList ID="cblLanguages" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="choice-list" />
                <asp:CustomValidator ID="cvLanguages" runat="server" CssClass="validator" ErrorMessage="Select at least one language." OnServerValidate="cvLanguages_ServerValidate" Display="Dynamic" ValidationGroup="vgPerson" />
            </div>

            <div class="panel">
                <h2 class="section-title">Occupation Section</h2>
                <div class="grid">
                    <div class="field">
                        <label>Occupation</label>
                        <asp:DropDownList ID="ddlOccupation" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlOccupation_SelectedIndexChanged" />
                        <asp:RequiredFieldValidator ID="rfvOccupation" runat="server" ControlToValidate="ddlOccupation" InitialValue="" CssClass="validator" ErrorMessage="Occupation is required." Display="Dynamic" ValidationGroup="vgPerson" />
                    </div>
                    <div class="field" id="licenseQuestionSection" runat="server">
                        <label>Has License?</label>
                        <asp:RadioButtonList ID="rblHasLicense" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="choice-list" AutoPostBack="true" OnSelectedIndexChanged="rblHasLicense_SelectedIndexChanged">
                            <asp:ListItem Text="Yes" Value="true" />
                            <asp:ListItem Text="No" Value="false" />
                        </asp:RadioButtonList>
                        <asp:CustomValidator ID="cvHasLicense" runat="server" CssClass="validator" ErrorMessage="Please select whether the person has a license." OnServerValidate="cvHasLicense_ServerValidate" Display="Dynamic" ValidationGroup="vgPerson" />
                    </div>
                    <div class="field" id="licenseNumberSection" runat="server">
                        <label>License Number</label>
                        <asp:TextBox ID="txtLicenseNumber" runat="server" />
                        <asp:CustomValidator ID="cvLicenseNumber" runat="server" CssClass="validator" ErrorMessage="License number is required for licensed occupations when Has License is Yes." OnServerValidate="cvLicenseNumber_ServerValidate" Display="Dynamic" ValidationGroup="vgPerson" />
                    </div>
                </div>
            </div>

            <div class="panel">
                <h2 class="section-title">File Upload</h2>
                <div class="grid">
                    <div class="field">
                        <label>Profile Photo</label>
                        <asp:FileUpload ID="fuPhoto" runat="server" />
                        <span class="small">Allowed: .jpg, .png. Maximum size: 2 MB.</span>
                        <div class="photo-preview"><asp:Literal ID="litPhotoPath" runat="server" /></div>
                    </div>
                    <div class="field">
                        <label>Terms and Conditions</label>
                        <asp:CheckBox ID="chkTerms" runat="server" Text="I agree to the terms and conditions" />
                        <asp:CustomValidator ID="cvTerms" runat="server" CssClass="validator" ErrorMessage="You must accept the terms and conditions." OnServerValidate="cvTerms_ServerValidate" Display="Dynamic" ValidationGroup="vgPerson" />
                    </div>
                </div>
            </div>

            <div class="panel">
                <div class="actions">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" ValidationGroup="vgPerson" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-secondary" OnClick="btnReset_Click" CausesValidation="false" />
                </div>
            </div>

            <div class="panel">
                <h2 class="section-title">Records</h2>
                <div class="table-wrap">
                    <asp:GridView ID="gvPersons" runat="server" AutoGenerateColumns="False" DataKeyNames="PersonId"
                        AllowPaging="true" PageSize="10" AllowSorting="true"
                        OnPageIndexChanging="gvPersons_PageIndexChanging"
                        OnSorting="gvPersons_Sorting"
                        OnRowCommand="gvPersons_RowCommand"
                        CssClass="gridview">
                        <Columns>
                            <asp:BoundField DataField="Name" HeaderText="Name" SortExpression="Name" />
                            <asp:BoundField DataField="Age" HeaderText="Age" SortExpression="Age" />
                            <asp:BoundField DataField="DateOfBirth" HeaderText="DOB" DataFormatString="{0:yyyy-MM-dd}" SortExpression="DateOfBirth" />
                            <asp:BoundField DataField="StateName" HeaderText="State" SortExpression="StateName" />
                            <asp:BoundField DataField="DistrictName" HeaderText="District" SortExpression="DistrictName" />
                            <asp:BoundField DataField="OccupationName" HeaderText="Occupation" SortExpression="OccupationName" />
                            <asp:BoundField DataField="Languages" HeaderText="Languages" SortExpression="Languages" />
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditRecord" CommandArgument="<%# Container.DataItemIndex %>" Text="Edit" />
                                    &nbsp;|&nbsp;
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteRecord" CommandArgument="<%# Container.DataItemIndex %>" Text="Delete" OnClientClick="return confirm('Are you sure you want to delete this record?');" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
