$(function () {

    $FRMSAVEPERFIL = $("#frmSavePerfil");

    buildTreeViewMenu();
    buildGridPerfilUrl();

    $("#CONTROLLER_NAME", $FRMSAVEPERFIL).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "str_Nombre",
        dataValueField: "Str_Value",
        change: function (e) {
            if (this.select() == -1) {
                this.value("");
                $("#partialControllerAction").html("");
            } else {
                var dataItem = this.dataItem(this.select());
                $.ajax({
                    dataType: "json",
                    url: "/PerfilV2/AjaxSelectControllerAction",
                    data: {
                        CONTROLLER_NAME: dataItem.Str_Value
                    },
                    success: function (data) {
                        var dataPerfilUrl = $("#gridPerfilUrl").data("kendoGrid").dataSource.data();
                        $(data).each(function (i, item) {
                            var selected = $.grep(dataPerfilUrl, function (row, i) {
                                return row.VISTA.toUpperCase() === item.str_Nombre.toUpperCase() && row.CONTROLADOR.toUpperCase() == dataItem.str_Nombre.toUpperCase();
                            }).length > 0;
                            item["selected"] = selected;
                        });
                        var kendoTemplate = kendo.template($("#templateControllerAction").html());
                        $("#partialControllerAction").html(kendo.render(kendoTemplate, data));
                    }
                });
            }
            $("#checkAll", $FRMSAVEPERFIL).prop("checked", false);
        }
    });

    $(".add", $FRMSAVEPERFIL).click(function (e) {
        e.preventDefault();
        var grid = $("#gridPerfilUrl").data("kendoGrid");
        var validators = [
            { control: "CONTROLLER_NAME", validators: ["required"] },
        ];
        if (validateInputs("tabPerfilUrl", validators)) {
            var controlador = $("#CONTROLLER_NAME", $FRMSAVEPERFIL).data("kendoComboBox").text();
            $(grid.dataSource.data()).each(function (i, dataItem) {
                if (dataItem.CONTROLADOR.toUpperCase() == controlador.toUpperCase()) {
                    grid.dataSource.remove(dataItem);
                }
            });
            $('[name="CONTROLLER_ACTION"]:checked', $FRMSAVEPERFIL).each(function (i, item) {
                var vista = $(item).val();
                var data = {
                    XID_PERFIL: $("#XID_PERFIL").val(),
                    DESCRIPCION: "/" + controlador + "/" + vista,
                    CONTROLADOR: controlador,
                    VISTA: vista,
                    FLG_ESTADO: true
                }
                grid.dataSource.add(data);
            });
            clearInputs("tabPerfilUrl");
            $("#partialControllerAction").html("");
            $("#checkAll", $FRMSAVEPERFIL).prop("checked", false);
        }
    });

    $("#checkAll", $FRMSAVEPERFIL).click(function () {
        $('[name="CONTROLLER_ACTION"]:checkbox', $FRMSAVEPERFIL).prop("checked", this.checked);
    });
    
    $("#frmSavePerfil").submit(function (e) {
        e.preventDefault();

        var treeView = $("#treeViewMenu").data("kendoTreeView");
        var grid = $("#gridPerfilUrl").data("kendoGrid");

        var formData = new FormData();
        formData.append("XID_PERFIL", $("#XID_PERFIL", this).val());
        formData.append("DESCRIPCION", $("#DESCRIPCION", this).val());
        formData.append("FLG_ESTADO", $("#FLG_ESTADO", this).is(":checked"));
        $.each(flattenTree(treeView.dataSource.view()), function (key, item) {
            var indeterminate = treeView
                .findByUid(item.uid)
                .find(":checkbox")
                .prop("indeterminate");

            if (item.checked || indeterminate) {
                formData.append("XIDS_MENU", item.id);
            }
        });
        $.each(grid.dataSource.data(), function (key, value) {
            formData.append("List_Perfil_Url[" + key + "].XID_PERFIL_URL", value.XID_PERFIL_URL);
            formData.append("List_Perfil_Url[" + key + "].XID_PERFIL", value.XID_PERFIL);
            formData.append("List_Perfil_Url[" + key + "].DESCRIPCION", value.DESCRIPCION);
            formData.append("List_Perfil_Url[" + key + "].CONTROLADOR", value.CONTROLADOR);
            formData.append("List_Perfil_Url[" + key + "].VISTA", value.VISTA);
            formData.append("List_Perfil_Url[" + key + "].FLG_ESTADO", value.FLG_ESTADO);
        });

        bootbox.confirm('<i class="fa fa-exclamation"></i><h2>¿Está seguro de que desea guardar este registro?</h2>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/PerfilV2/AjaxSavePerfil",
                    contentType: false,
                    processData: false,
                    data: formData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            showErrorModelState("frmSavePerfil", data.Errors);
                        }
                        else {
                            buildGridPerfil();
                            $("#contenedor").modal("hide");
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});

function buildTreeViewMenu() {
    $("#treeViewMenu").html("");

    var dataSource = new kendo.data.HierarchicalDataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PerfilV2/AjaxSelectMenu"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_PERFIL: $("#XID_PERFIL", $FRMSAVEPERFIL).val()
                };
            }
        },
        schema: {
            model: {
                children: "items"
            }
        }
    });

    $("#treeViewMenu").kendoTreeView({
        checkboxes: {
            checkChildren: true
        },
        dataSource: dataSource,
        messages: {
            loading: "Cargando..."
        }
    });
}

function buildGridPerfilUrl() {
    $("#gridPerfilUrl").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PerfilV2/AjaxSelectPerfilUrl"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_PERFIL: $("#XID_PERFIL", $FRMSAVEPERFIL).val()
                };
            }
        },
        schema: {
            model: {
                fields: {
                    XID_PERFIL_URL: { type: "string" },
                    XID_PERFIL: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    CONTROLADOR: { type: "string" },
                    VISTA: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        group: [
            { field: "CONTROLADOR" }
        ]
    });

    $("#gridPerfilUrl").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        resizable: true,
        selectable: true,
        columns: [
            {
                field: "XID_PERFIL_URL",
                title: "XID_PERFIL_URL",
                hidden: true
            }, {

                field: "VISTA",
                title: "VISTA",
                width: 100
            }],
        change: function (e) {
            var dataItem = this.dataItem(this.select());
            var comboBox = $("#CONTROLLER_NAME").data("kendoComboBox");
            if (dataItem && dataItem.CONTROLADOR != "") {
                var selected = $.grep(comboBox.dataSource.view(), function (item) {
                    return (item.str_Nombre.toUpperCase() == dataItem.CONTROLADOR.toUpperCase());
                });
                if (selected.length > 0) {
                    comboBox.value(selected[0].Str_Value);
                } else {
                    comboBox.value("");
                }
            } else {
                comboBox.value("");
            }
            comboBox.trigger("change");
        }
    });
}