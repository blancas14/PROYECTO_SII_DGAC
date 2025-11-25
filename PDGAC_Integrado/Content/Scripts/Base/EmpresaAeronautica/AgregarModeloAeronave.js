$(document).ready(function () {
    cargarGridAeronaves();

    $("#XID_TIPO_AERONAVE_MODELO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#GridModelo").on("click", ".k-grid-EliminarLicencia", function (e) {
        e.preventDefault();
        var grid = $("#GridModelo").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        
        var T_GEND_TP_AERO_PERSONA_JUR = {
            XID_TP_AERO_PERSONA_JUR: dataItem.XID_TP_AERO_PERSONA_JUR,
            ID_USUARIO_ACT: null,
            FEC_ACT: null
        }

        bootbox.confirm("<b>¿Esta seguro que desea eliminar el tipo modelo de aeronave?. ¡Este procedimiento es irreversible!.</b>", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/EmpresaAeronautica/SaveAddModeloAeronave',
                    type: 'POST',
                    data: JSON.stringify({ objModelo: T_GEND_TP_AERO_PERSONA_JUR }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorAeronave", "ulListaErrorAeronave", data.errores);
                        } else {
                            $("#XID_TIPO_AERONAVE_MODELO").data("kendoComboBox").value('');
                            $("body").find("#GridModelo").data('kendoGrid').dataSource.page(1);
                            //$("body").find("#GridModelo").data('kendoGrid').refresh();

                            //grid.data("kendoGrid").dataSource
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
    });
});

$("#btnAgregarModelo").bind("click", function () {

    if (validDatosTipoAeronave()){   

    var T_GEND_TP_AERO_PERSONA_JUR = {
        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val().trim(),
        XID_TIPO_AERONAVE_MODELO: $("#XID_TIPO_AERONAVE_MODELO").data("kendoComboBox").value(),
        ID_USUARIO_REG: null,
        FEC_REG: null
    }

    console.log(T_GEND_TP_AERO_PERSONA_JUR);

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/EmpresaAeronautica/SaveAddModeloAeronave',
        type: 'POST',
        data: JSON.stringify({ objModelo: T_GEND_TP_AERO_PERSONA_JUR }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorAeronave", "ulListaErrorAeronave", data.errores);
            } else {
                $("#XID_TIPO_AERONAVE_MODELO").data("kendoComboBox").value('');
                $("body").find("#GridModelo").data('kendoGrid').dataSource.read();
                $("body").find("#GridModelo").data('kendoGrid').refresh();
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


function cargarGridAeronaves() {
    $("#GridModelo").html('');
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/EmpresaAeronautica/ListarTipoModelo",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objPersonaJuridica: $('#XID_PERSONA_JURIDICA').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_TP_AERO_PERSONA_JUR",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PERSONA_JURIDICA: { type: "string" },
                    XID_TIPO_AERONAVE_MODELO: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    ABREVIACION:{ type: "string"}
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });
    console.log(dataSource);

    var grid = $("#GridModelo").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_TP_AERO_PERSONA_JUR",
                title: "XID_TP_AERO_PERSONA_JUR",
                hidden: true
            }, {
                field: "XID_TIPO_AERONAVE_MODELO",
                title: "XID_TIPO_AERONAVE_MODELO",
                hidden: true
            }, {
                field: "XID_TIPO_AERONAVE_MODELO",
                title: "XID_TIPO_AERONAVE_MODELO",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCION",
                width: 180
            }, {
                field: "ABREVIACION",
                title: "ABREVIACION",
                width: 60
            }, {
                title: "<div align=center>ELIMINAR</div>",
                template: "<div align=center> " +
                          "<a class='btn btn-primary btn-xs k-grid-EliminarLicencia' data-toggle='tooltip' data-placement='bottom' title='Eliminar Licencia'><span class='glyphicon glyphicon-trash'></span></a> " +
                          "</div>",
                width: 30
            }]
    }).data("kendoGrid");

}

function validDatosTipoAeronave() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    
    if ($("#XID_TIPO_AERONAVE_MODELO").data("kendoComboBox").value() == null || $("#XID_TIPO_AERONAVE_MODELO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_AERONAVE_MODELO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_AERONAVE_MODELO": [{ ErrorMessage: "Debe seleccionar el tipo de modelo de aeronave" }] })
    }
    
    if (flg) {
        $("#divErrorAeronave").hide();
    }
    else {
        $("#divErrorAeronave").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAeronave"></ul>');
        errorAddJS("divErrorAeronave", "ulListaErrorAeronave", objData)
    }

    return flg;
}