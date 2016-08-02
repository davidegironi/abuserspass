#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model.Helpers;
using AB.UI.GHF;
using AB.UsersPass.Manager.Objects.View;
using AB.UsersPass.Model;
using AB.UsersPass.Model.Entity;
using AB.UsersPass.Model.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Zuby.ADGV;

namespace AB.UsersPass.Manager
{
    public partial class FormPassUsers : ABUIGHFForm
    {
        private TabElement tabElement_tabHome = new TabElement();
        private TabElement tabElement_tabExtra = new TabElement();

        private ABUsersPassModel userspasspmodel = new ABUsersPassModel(true);

        public FormPassUsers()
        {
            InitializeComponent();
            textBox_password.PasswordChar = '*';
            textBox_passwordRepeat.PasswordChar = '*';
            labelPasswordRepeat.Visible = false;
            labelRepeatPasswordEditInfo.Visible = false;
            textBox_passwordRepeat.Visible = false;

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;
        }

        public FormPassUsers(ABUIGHFApplication uighfapplication)
            : this()
        {
            ABUIGHFApplication.ReloadAfterUserLogin(uighfapplication);
        }

        protected override void InitializeTabElements()
        {
            //set Readonly OnSetEditingMode for Controls
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(DataGridView));
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(AdvancedDataGridView));

            //set Main BindingSource
            BindingSourceMain = vPassUsersBindingSource;
            GetDataSourceMain = GetDataSource_main;

            //set Main TabControl
            TabControlMain = tabControl_main;

            //set Main Panels
            PanelFiltersMain = panel_filters;
            PanelListMain = panel_list;
            PanelsExtraMain = null;

            //tabHome Element
            tabElement_tabHome.TabPageElement = tabPage_tabHome;
            tabElement_tabHome.ElementItem = new TabElement.TabElementItem()
            {
                PanelData = panel_tabHome_data,
                PanelActions = panel_tabHome_actions,
                PanelUpdates = panel_tabHome_updates,

                ParentBindingSourceList = vPassUsersBindingSource,
                GetParentDataSourceList = GetDataSource_main,

                BindingSourceEdit = ugp_passusersBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabHome,

                AfterSaveAction = AfterSaveAction_tabHome,

                IsConcurrencyHelperEnabled = true,
                GetConcurrencyHelperRecord = GetConcurrencyHelperRecord_tabHome,

                IsConsistencyCheckOnSaveEnabled = true,
                GetEditValues = GetDataSourceEditValues_tabHome,
                AreEditValuesChanged = AreDataSourceEditValuesChanged_tabHome,
                EditValuesViewerParseFieldValuesFunc = null,
                EditValuesViewerParseFieldNameDict = null,

                AddButton = button_tabHome_new,
                IsAddButtonDefaultClickEventAttached = false,
                UpdateButton = button_tabHome_edit,
                IsUpdateButtonDefaultClickEventAttached = false,
                RemoveButton = button_tabHome_delete,
                SaveButton = button_tabHome_save,
                IsSaveButtonDefaultClickEventAttached = false,
                CancelButton = button_tabHome_cancel,
                IsCancelButtonDefaultClickEventAttached = false,

                Add = Add_tabHome,
                Update = Update_tabHome,
                Remove = Remove_tabHome
            };

            //tabExtraattributes
            tabElement_tabExtra.TabPageElement = tabPage_tabExtra;
            tabElement_tabExtra.ElementListItem = new TabElement.TabElementListItem()
            {
                PanelFilters = null,
                PanelList = panel_tabExtra_list,

                PanelData = panel_tabExtra_data,
                PanelActions = panel_tabExtra_actions,
                PanelUpdates = null,

                BindingSourceList = vPassUsersExtraBindingSource,
                GetDataSourceList = GetDataSourceList_tabExtra,

                BindingSourceEdit = ugp_passusersextraBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabExtra,
                AfterSaveAction = null,

                IsConcurrencyHelperEnabled = false,

                IsConsistencyCheckOnSaveEnabled = false,

                AddButton = null,
                UpdateButton = null,
                RemoveButton = button_tabExtra_delete,
                SaveButton = null,
                CancelButton = null,

                Add = null,
                Update = null,
                Remove = Remove_tabExtra
            };

            TabElements.Add(tabElement_tabHome);
            TabElements.Add(tabElement_tabExtra);
        }

        private void FormPassUsers_Load(object sender, EventArgs e)
        {
            //set main sort
            IsBindingSourceLoading = true;
            advancedDataGridView_main.SortASC(advancedDataGridView_main.Columns[1]);
            IsBindingSourceLoading = false;

            ReloadView();
        }

        private object GetDataSource_main()
        {
            //set sub sort
            IsBindingSourceLoading = true;
            advancedDataGridView_tabExtra_main.CleanFilterAndSort();
            advancedDataGridView_tabExtra_main.SortASC(advancedDataGridView_tabExtra_main.Columns[1]);
            IsBindingSourceLoading = false;

            IEnumerable<VPassUsers> vPassUsers =
                userspasspmodel.PassUsers.List().Select(
                r => new VPassUsers
                {
                    users_id = r.users_id,
                    passusers_id = r.passusers_id,
                    username = r.passusers_username,
                    name = r.passusers_name
                }).ToList();

            return ABDataTableUtils.ToDataTable<VPassUsers>(vPassUsers);
        }

        /// <summary>
        /// Filter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_FilterStringChanged(object sender, EventArgs e)
        {
            vPassUsersBindingSource.Filter = advancedDataGridView_main.FilterString;
        }

        /// <summary>
        /// Sorter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_SortStringChanged(object sender, EventArgs e)
        {
            vPassUsersBindingSource.Sort = advancedDataGridView_main.SortString;
        }


        #region tabHome

        private object GetDataSourceEdit_tabHome()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<ugp_passusers, ABUsersPassModel>(userspasspmodel.PassUsers, vPassUsersBindingSource, new string[] { "passusers_id" });
        }

        private void AfterSaveAction_tabHome(object item)
        {
            ABUIGHFData.SetBindingSourcePosition<ugp_passusers, ABUsersPassModel>(userspasspmodel.PassUsers, item, vPassUsersBindingSource);
        }

        private Nullable<ConcurrencyHelperRecord> GetConcurrencyHelperRecord_tabHome(object item)
        {
            return ABUIGHFData.GetConcurrencyHelperRecord<ugp_passusers, ABUsersPassModel>(userspasspmodel.PassUsers, item);
        }

        private IDictionary<string, object> GetDataSourceEditValues_tabHome()
        {
            return ABUIGHFData.LoadPropertyValuesFromCurrentBindingSource<ugp_passusers, ABUsersPassModel>(userspasspmodel.PassUsers, vPassUsersBindingSource, new string[] { "passusers_id" });
        }

        private bool AreDataSourceEditValuesChanged_tabHome(object item, IDictionary<string, object> values)
        {
            return ABUIGHFData.ArePropertyValuesChanged<ugp_passusers, ABUsersPassModel>(userspasspmodel.PassUsers, item, values);
        }

        private void button_tabHome_new_Click(object sender, EventArgs e)
        {
            if (!CheckButtonPermission(ButtonPermission.Add, tabElement_tabHome))
                return;

            if (AddClick(tabElement_tabHome))
            {
                labelPasswordRepeat.Visible = true;
                labelRepeatPasswordEditInfo.Visible = false;
                textBox_passwordRepeat.Visible = true;
                textBox_password.ReadOnly = false;
                textBox_password.Text = "";
                textBox_passwordRepeat.Text = "";

                ((ugp_passusers)ugp_passusersBindingSource.Current).passusers_enabled = true;
                ugp_passusersBindingSource.ResetBindings(true);
            }
        }

        private void button_tabHome_edit_Click(object sender, EventArgs e)
        {
            if (!CheckButtonPermission(ButtonPermission.Update, tabElement_tabHome))
                return;

            if (UpdateClick(tabElement_tabHome))
            {
                passusers_usernameTextBox.ReadOnly = true;

                labelPasswordRepeat.Visible = true;
                labelRepeatPasswordEditInfo.Visible = true;
                textBox_passwordRepeat.Visible = true;
                textBox_password.ReadOnly = false;
                textBox_password.Text = "";
                textBox_passwordRepeat.Text = "";
            }
        }

        private void button_tabHome_save_Click(object sender, EventArgs e)
        {
            if (!(CheckButtonPermission(ButtonPermission.Add, tabElement_tabHome, false) || CheckButtonPermission(ButtonPermission.Update, tabElement_tabHome, false) || CheckButtonPermission(ButtonPermission.Remove, tabElement_tabHome, false)))
            {
                ShowPermissionAlert(languageBase.formPermissionsDeniedActionText);
                return;
            }

            bool dosave = false;
            if (tabElement_tabHome.CurrentEditingMode == EditingMode.C ||
                (tabElement_tabHome.CurrentEditingMode == EditingMode.U && (!String.IsNullOrEmpty(textBox_password.Text) || !String.IsNullOrEmpty(textBox_passwordRepeat.Text))))
            {
                string[] errors = new string[] { };
                if (ABUsersPassPassword.IsPasswordValid(textBox_password.Text, textBox_passwordRepeat.Text, ref errors))
                {
                    string passwordhash = ABUsersPassPassword.BuildPassHash(textBox_password.Text);
                    if (!String.IsNullOrEmpty(passwordhash))
                    {
                        ((ugp_passusers)ugp_passusersBindingSource.Current).passusers_passhash = passwordhash;
                        dosave = true;
                    }
                }
                else
                {
                    MessageBox.Show(String.Join("\n", errors), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                dosave = true;
            }

            if (dosave)
            {
                if (SaveClick(tabElement_tabHome))
                {
                    labelPasswordRepeat.Visible = false;
                    labelRepeatPasswordEditInfo.Visible = false;
                    textBox_passwordRepeat.Visible = false;
                    textBox_password.ReadOnly = true;

                    ReloadView();
                }
            }
        }

        private void button_tabHome_cancel_Click(object sender, EventArgs e)
        {
            if (!(CheckButtonPermission(ButtonPermission.Add, tabElement_tabHome, false) || CheckButtonPermission(ButtonPermission.Update, tabElement_tabHome, false) || CheckButtonPermission(ButtonPermission.Remove, tabElement_tabHome, false)))
            {
                ShowPermissionAlert(languageBase.formPermissionsDeniedActionText);
                return;
            }

            if (CancelClick(tabElement_tabHome))
            {
                labelPasswordRepeat.Visible = false;
                labelRepeatPasswordEditInfo.Visible = false;
                textBox_passwordRepeat.Visible = false;
                textBox_password.ReadOnly = true;
            }
        }

        private void Add_tabHome(object item)
        {
            ABUIGHFData.Add<ugp_passusers, ABUsersPassModel>(userspasspmodel.PassUsers, item);
        }

        private void Update_tabHome(object item)
        {
            ABUIGHFData.Update<ugp_passusers, ABUsersPassModel>(userspasspmodel.PassUsers, item);
        }

        private void Remove_tabHome(object item)
        {
            ABUIGHFData.Remove<ugp_passusers, ABUsersPassModel>(userspasspmodel.PassUsers, item);
        }

        #endregion


        #region tabExtra

        /// <summary>
        /// Filter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_tabExtra_main_FilterStringChanged(object sender, EventArgs e)
        {
            vPassUsersExtraBindingSource.Filter = advancedDataGridView_tabExtra_main.FilterString;
        }

        /// <summary>
        /// Sorter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_tabExtra_main_SortStringChanged(object sender, EventArgs e)
        {
            vPassUsersExtraBindingSource.Sort = advancedDataGridView_tabExtra_main.SortString;
        }

        private object GetDataSourceList_tabExtra()
        {
            object ret = null;

            int passusers_id = -1;
            if (vPassUsersBindingSource.Current != null)
            {
                passusers_id = (((DataRowView)vPassUsersBindingSource.Current).Row).Field<int>("passusers_id");
            }

            //load datasource
            IEnumerable<VPassUsersExtra> vPassUsersExtra =
                userspasspmodel.PassUsersExtra.List(
                q => q.passusers_id == passusers_id).Select(
                r => new VPassUsersExtra
                {
                    passusersextra_id = r.passusersextra_id,
                    passusers_id = r.passusers_id,
                    key = r.passusersextra_key,
                    datetime = r.passusersextra_datetime
                }).ToList();

            ret = ABDataTableUtils.ToDataTable<VPassUsersExtra>(vPassUsersExtra);

            return ret;
        }

        private object GetDataSourceEdit_tabExtra()
        {
            return ABUIGHFData.LoadEntityFromCurrentBindingSource<ugp_passusersextra, ABUsersPassModel>(userspasspmodel.PassUsersExtra, vPassUsersExtraBindingSource, new string[] { "passusersextra_id" });
        }

        private void Remove_tabExtra(object item)
        {
            ABUIGHFData.Remove<ugp_passusersextra, ABUsersPassModel>(userspasspmodel.PassUsersExtra, item);
        }

        #endregion


    }
}
