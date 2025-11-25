$(document).ready(function () {
    $('#FLG_ESTADO').bootstrapToggle({
        on: 'Activo',
        off: 'Inactivo'
    });

    $("#XID_PV_PERMISO_AMBITO").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
    });

    $("#XID_PV_TIPO_AMBITO").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_PV_TIPO_AMBITO").data("kendoComboBox").value()) != "" && $("#XID_PV_TIPO_AMBITO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/PvGestionMaestros/ListaPermisoAmbitoConfigurados',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XID_PV_TIPO_AMBITO: $.trim($("#XID_PV_TIPO_AMBITO").data("kendoComboBox").value()),
                            Flg_Considerar_Todos: "0"
                        }),
                        beforeSend: function () {
                            var comboBox = $("#XID_PV_PERMISO_AMBITO").data("kendoComboBox");
                            if (comboBox) {
                                comboBox.value('');
                                comboBox.dataSource.data([]);
                            }
                        },
                        success: function (JsonResponse) {
                            data = JsonResponse.l_PermisoAmbito;
                            data.unshift({ XID_PV_PERMISO_AMBITO: "", DESCRIPCION_ESP: "" });
                            if (data.length == 1) {
                                $("#XID_PV_PERMISO_AMBITO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                    placeholder: "[LA LISTA DE AUTORIZACIONES EN ESTE AMBITO SE ENCUENTRA VACIO, POR FAVOR ELIJA OTRO AMBITO]"
                                });
                            } else {
                                $("#XID_PV_PERMISO_AMBITO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                    placeholder: "[SELECCIONE]",
                                    dataTextField: "DESCRIPCION_ESP",
                                    dataValueField: "XID_PV_PERMISO_AMBITO",
                                    dataSource: data,
                                    change: function () {
                                        var cmb = this;
                                        if (cmb.selectedIndex < 0) {
                                            cmb.value('');
                                        }  
                                    },
                                });
                            }
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                }
                else {
                    var lObjeto = [];
                    lObjeto.push({
                        value: "",
                        text: ""
                    });
                    $("#XID_PV_PERMISO_AMBITO").data("kendoComboBox").value("");
                    $("#XID_PV_PERMISO_AMBITO").data("kendoComboBox").text("");
                    $("#XID_PV_PERMISO_AMBITO").data("kendoComboBox").setDataSource(lObjeto);
                }
            }
        }
    });

    $("#XID_PV_MOTIVO_VUELO").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    if ($("#XID_PV_MOT_VUE_X_PER_AMB").val().trim() == null || $("#XID_PV_MOT_VUE_X_PER_AMB").val().trim() == "") {
        $(`#XID_PV_TIPO_AMBITO`).data("kendoComboBox").enable(true);
        $(`#XID_PV_PERMISO_AMBITO`).data("kendoComboBox").enable(true);
        $(`#XID_PV_MOTIVO_VUELO`).data("kendoComboBox").enable(true);
    }
    else {
        $(`#XID_PV_TIPO_AMBITO`).data("kendoComboBox").enable(false);
        $(`#XID_PV_PERMISO_AMBITO`).data("kendoComboBox").enable(false);
        $(`#XID_PV_MOTIVO_VUELO`).data("kendoComboBox").enable(false);
    }
});

function validDatosMotVueXPerAmb() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($.trim($("#XID_PV_TIPO_AMBITO").data("kendoComboBox").value()) == "" || $("#XID_PV_TIPO_AMBITO").data("kendoComboBox").value() == null)
    {
        flg = false;
        $('[aria-owns="XID_PV_TIPO_AMBITO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PV_TIPO_AMBITO": [{ ErrorMessage: "Debe Seleccionar el el Tipo de Ambito" }] })
    }
    if ($.trim($("#XID_PV_PERMISO_AMBITO").data("kendoComboBox").value()) == "" || $("#XID_PV_PERMISO_AMBITO").data("kendoComboBox").value() == null) {
        flg = false;
        $('[aria-owns="XID_PV_PERMISO_AMBITO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PV_PERMISO_AMBITO": [{ ErrorMessage: "Debe seleccionar el Tipo de Autorización" }] })
    }
    if ($.trim($("#XID_PV_MOTIVO_VUELO").data("kendoComboBox").value()) == "" || $("#XID_PV_MOTIVO_VUELO").data("kendoComboBox").value() == null) {
        flg = false;
        $('[aria-owns="XID_PV_MOTIVO_VUELO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PV_MOTIVO_VUELO": [{ ErrorMessage: "Debe seleccionar el Motivo de Vuelo" }] })
    }
    if (flg) {
        $("#divErrorMotVueXPerAmb").hide();
    }
    else {
        $("#divErrorMotVueXPerAmb").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMotVueXPerAmb"></ul>');
        errorAddJS("divErrorMotVueXPerAmb", "ulListaErrorMotVueXPerAmb", objData)
    }
    return flg;
}

$("#btnRegistrarMotVueXPerAmb").bind("click", function () {
    if (validDatosMotVueXPerAmb()) {
        var T_GEND_PV_MOT_VUE_X_PER_AMB = {
            XID_PV_MOT_VUE_X_PER_AMB: $("#XID_PV_MOT_VUE_X_PER_AMB").val().trim(),
            XID_PV_TIPO_AMBITO: $.trim($("#XID_PV_TIPO_AMBITO").data("kendoComboBox").value()),
            XID_PV_PERMISO_AMBITO: $.trim($("#XID_PV_PERMISO_AMBITO").data("kendoComboBox").value()),  
            XID_PV_MOTIVO_VUELO: $.trim($("#XID_PV_MOTIVO_VUELO").data("kendoComboBox").value()),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/PvGestionMaestros/SaveMotivoVueloXPermisoAmbito',
            type: 'POST',
            data: JSON.stringify({ o_GEND_PV_MOT_VUE_X_PER_AMB: T_GEND_PV_MOT_VUE_X_PER_AMB }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorPermisoAmbito", "ulListaErrorPermisoAmbito", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    cargarGridMotVueXPerAmb();
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
    }
});