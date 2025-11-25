$(document).ready(function () {



    cargarGridSuspensionPV();

    $("#addNewEmpresaGiroAirOpe").click(function () {

        var url = $(this).attr('data-url');
        modalAjaxRequestGet2(url, "", "", "");

    });

    $("#gridTipoInspecEmpCoordDSAirOpe").on("click", ".k-grid-EditarTipoEmpAirOpe", function (e) {
        e.preventDefault();
        var grid = $("#gridTipoInspecEmpCoordDSAirOpe").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem.XPERSONA_JURIDICA);


        var url = '/TipoInspectorEmpCoordDS/EmpresaGiroAirOpe?Index=' + dataItem.XPERSONA_JURIDICA + '^' + dataItem.XTIPO_INSPECTOR_DS + '^' + dataItem.XINSPECTOR;
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal2";
        var seccionContenedor = ".contenedor2";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
                bloquoteModal();
            },
            success: function (data) {

                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
                desbloqObject();
                desbloqModal();

            }
        });

    });

    $("#gridTipoInspecEmpCoordDSAirOpe").on("click", ".k-grid-EliminarTipoEmpAirOpe", function (e) {
        e.preventDefault();
        var grid = $("#gridTipoInspecEmpCoordDSAirOpe").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem.XPERSONA_JURIDICA);


        var T_GENM_TIPO_INSPECTOR_EMP_DS = {
            ID_TIPO_INSPECTOR_EMP: 0,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XPERSONA_JURIDICA: dataItem.XPERSONA_JURIDICA,
            XTIPO_INSPECTOR_DS: dataItem.XTIPO_INSPECTOR_DS,
            XINSPECTOR: dataItem.XINSPECTOR

        }

        bootbox.confirm("¿Desea eliminar la asociación de empresa con giro?", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/TipoInspectorEmpCoordDS/EliminarAsociacionEmpresa',
                    type: 'POST',
                    data: JSON.stringify({ obj_Tipo_Insp_Emp_DS: T_GENM_TIPO_INSPECTOR_EMP_DS }),
                    beforeSend: function () {
                        bloquoteObject();
                        bloquoteModal();
                    },
                    success: function (data) {

                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorTipoInspectorEmpCoordiDS", "ulListaErrorTipoInspectorEmpCooridDS", data.errores);
                        } else {

                            $('#gridTipoInspecEmpCoordDSAirOpe').data('kendoGrid').dataSource.read();
                            $('#gridTipoInspecEmpCoordDSAirOpe').data('kendoGrid').refresh();

                        }

                        desbloqObject();
                        desbloqModal();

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

function cargarGridSuspensionPV() {

    $("#gridSuspensionPVDS").html('');
    var dataSourceTipoInspecEmpCoordDSAirOpe = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: "POST",
                url: "/SuspensionPV/ListarSuspensionPVDS",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objINSPECTOR: $('#txtInspectorDS').val() });
            }
        },
        schema: {
            data: "l_GENM_SUSPENSION_PV_DS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PERSONA_JURIDICA: { type: "string" },
                    XID_INSPECTOR: { type: "string" },
                    XRAZONSOCIAL: { type: "string" }
                }
            }
        },
        //pageSize: 10,
        //serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridSuspensionPVDS").kendoGrid({

        dataSource: dataSourceTipoInspecEmpCoordDSAirOpe,
        scrollable: true,
        detailTemplate: '<div class="gridDetSuspensionPV"></div>',
        detailInit: detailInit,
        columns: [
            {
                field: "XID_PERSONA_JURIDICA",
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "XID_INSPECTOR",
                title: "ID_INSPECTOR",
                hidden: true
            }, {
                field: "XRAZONSOCIAL",
                title: "RAZÓN SOCIAL",
                flex: 1
            }/*, {
                title: "<div align=center>ACCIONES</div>",
                template: "<div align=center> " +
                          "<a class='btn btn-primary btn-xs k-grid-EliminarTipoEmpAirOpe' data-toggle='tooltip' data-placement='bottom' title='Eliminar Asociación'><span class='glyphicon glyphicon-trash'></span></a>" +
                          "</div>",
                width: 100
            }*/]
    }).data("kendoGrid");


}

function detailInit(e) {

    var cord_tec = $("#txtCoordTec").val();

    var dataSourceGiroHabDet = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: "POST",
                url: "/SuspensionPV/ListarDetSuspensionPVDS",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objInspector: e.data.XID_INSPECTOR, objPersonaJuridica: e.data.XID_PERSONA_JURIDICA });
            }
        },
        schema: {
            data: "l_GENM_DET_SUSPENSION_PV_DS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_SUSPENSION_PV_DS: { type: "string" },
                    DES_ANO: { type: "string" },
                    DESCRIPCION_GIRO: { type: "string" },
                    DESCRIPCION_HABILITACION: { type: "string" },
                    XFECHA_SUSPENSION: { type: "string" },
                    DESCRIPCION_TIPO_DOCUMENTO: { type: "string" }
                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });

    var detailRow = e.detailRow;


        detailRow.find(".gridDetSuspensionPV").kendoGrid({

            dataSource: dataSourceGiroHabDet,
            scrollable: false,
            sortable: true,
            columns: [
                {
                    field: "XID_SUSPENSION_PV_DS",
                    title: "ID_SUSPENSION_PV_DS",
                    hidden: true
                }, {
                    field: "DES_ANO",
                    title: "SUSPENSIÓN",
                    width: 140
                }, {
                    field: "DESCRIPCION_GIRO",
                    title: "GIRO",
                    width: 100
                }, {
                    field: "DESCRIPCION_HABILITACION",
                    title: "HABILITACION",
                    width: 100
                }, {
                    field: "XFECHA_SUSPENSION",
                    title: "F. SUSPENSION",
                    width: 100
                }, {
                    field: "DESCRIPCION_TIPO_DOCUMENTO",
                    title: "TIPO SUSPENSION",
                    width: 120
                }, {
                    command: [{
                        name: "edit",
                        text: " ",
                        template: "<div align=center><a class='btn btn-primary btn-xs k-grid-edit k-grid-update' data-toggle='tooltip' data-placement='bottom' title='Editar'><span class='glyphicon glyphicon-edit'></span></a></div>",
                        click: EditarSuspensionPV
                    }/*,
                    {
                        name: "delete",
                        text: " ",
                        template: "<div align=center><a class='btn btn-primary btn-xs k-grid-delete' data-toggle='tooltip' data-placement='bottom' title='Eliminar'><span class='glyphicon glyphicon-trash'></span></a></div>",
                        click: EliminarGiroHabilitacion
                    }*/],
                    title: "<div align=center>ACCIONES</div>",
                    width: "100px"
                }]
        });
    
}

function EditarSuspensionPV(e) {
    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
    console.log(dataItem.XID_SUSPENSION_PV_DS);

    var url = '/SuspensionPV/SuspensionPV?Index=' + dataItem.XID_SUSPENSION_PV_DS;
    var divModal = $(this).attr('data-div');
    var divContenedor = $(this).attr('data-contenedor');

    var seccionModal = ".seccionModal2";
    var seccionContenedor = ".contenedor2";

    if (divModal) {
        seccionModal = "#" + divModal;
    }

    if (divContenedor) {
        seccionContenedor = "#" + divContenedor;
    }

    $.ajax({
        url: url,
        beforeSend: function () {
            bloquoteObject();
            bloquoteModal();
        },
        success: function (data) {

            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
            desbloqObject();
            desbloqModal();

        }
    });

}

function EliminarGiroHabilitacion(e) {
    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
    console.log(dataItem.XTIPO_INSPECTOR_EMP_DS);

    var T_GENM_TIPO_INSPECTOR_EMP_DS = {
        ID_TIPO_INSPECTOR_EMP: 0,
        ID_USUARIO_REG: null,
        FEC_REG: null,
        ID_USUARIO_ACT: null,
        FEC_ACT: null,
        XTIPO_INSPECTOR_EMP_DS: dataItem.XTIPO_INSPECTOR_EMP_DS

    }

    bootbox.confirm("¿Desea eliminar el registro seleccionado?", function (res) {
        if (res) {

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/TipoInspectorEmpCoordDS/EliminarEmpresaGiroAirOpe',
                type: 'POST',
                data: JSON.stringify({ obj_Tipo_Insp_Emp_DS: T_GENM_TIPO_INSPECTOR_EMP_DS }),
                beforeSend: function () {
                    bloquoteObject();
                    bloquoteModal();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorTipoInspectorEmpCoordiDS", "ulListaErrorTipoInspectorEmpCooridDS", data.errores);
                    } else {

                        $('#gridTipoInspecEmpCoordDSAirOpe').data('kendoGrid').dataSource.read();
                        $('#gridTipoInspecEmpCoordDSAirOpe').data('kendoGrid').refresh();

                    }

                    desbloqObject();
                    desbloqModal();

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });

        }
    });

}