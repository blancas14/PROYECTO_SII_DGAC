var VerRegistrosDeHoy = false;
$(document).ready(function () {
    $("#TXT_FECHA_INI").css("width", "100%").kendoDatePicker();
    $("#TXT_FECHA_FIN").css("width", "100%").kendoDatePicker();
    $("#ID_TIPO_CENTRO_MEDICO").css("width", "100%").kendoComboBox().data("kendoComboBox").input.attr("readonly", true);
    $("#ID_TIPO_DOCUMENTO").css("width", "100%").kendoComboBox().data("kendoComboBox").input.attr("readonly", true);
    $("#ID_TIPO_MOTIVO_EVA_LIC").css("width", "100%").kendoComboBox().data("kendoComboBox").input.attr("readonly", true);
    $("#FLG_APTO").css("width", "100%").kendoComboBox().data("kendoComboBox").input.attr("readonly", true);
    $("#FECHA_EXAMEN").css("width", "100%").kendoDatePicker();

    cargarGrid();

    $("#btnBuscar").click(function () {
        VerRegistrosDeHoy = false;
        if (validDatos()) {
            if (validFecha()) {
                cargarGrid();
            }
        }
    });

    $("#btnBuscarFichasDeHoy").click(function () {
        VerRegistrosDeHoy = true;
        limpiarDatos();
        cargarGrid();
    });

    $("#btnLimpiar").click(function () {
        VerRegistrosDeHoy = false;
        limpiarDatos();
        cargarGrid();
    });

    $("#grid").on("click", ".k-grid-Visualizar", function (e) {
        e.preventDefault();
        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {
            var urlx = '/FichaExamen/Registrar';
            var url = urlx + '?Index=' + itemData.XID_FICHA_EXAMEN + '&Xid_Empresa=' + itemData.XID_PERS_JUR_CENTRO_MED;
            window.location = url;
        }
    });

    $("#grid").on("click", ".k-grid-RptFichaExamen", function (e) {
        e.preventDefault();
        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null)
            modalAjaxReporte("/FichaExamen/DownloadFichaMedica", { XID_FICHA_EXAMEN: itemData.XID_FICHA_EXAMEN });
    });

    $("#grid").on("click", ".k-grid-Descalificar", function (e) {
        e.preventDefault();
        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {
            if (itemData.FLG_REVISADO_EXAM) {
                bootbox.confirm("¿Está seguro que desea descalificar la Ficha de Examen?", function (result) {
                    if (result) {
                        $.ajax({
                            url: 'Descalificar',
                            data: {
                                xid_ficha: itemData.XID_FICHA_EXAMEN
                            },
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                desbloqObject();
                                console.log(data);
                                if (!data.rpta) {
                                    bootbox.alert(data.errores);
                                } else {
                                    bootbox.alert(data.errores);
                                    cargarGrid();
                                }
                            }
                        });
                    }
                });
            }
            else {
                bootbox.alert("La ficha de Examen seleccionada ya se encuentra descalificada");
            }
        }
    });

    $("#grid").on("click", ".k-grid-BloquearDesbloquearRevisionOtrosCentrosMedicos", function (e) {
        e.preventDefault();
        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {
            if (!itemData.FLG_APTO) {
                var mensaje = !itemData.FLG_PERMIT_REV_OTRO_CENTRO_MED ? "¿Estas seguro que desea habilitar que otros Centros Médicos puedan evaluar a este paciente NO APTO?" : "¿Estas seguro que desea deshabilitar que otros Centros Médicos puedan evaluar a este paciente NO APTO?";
                bootbox.confirm(mensaje, function (result) {
                    if (result) {
                        $.ajax({
                            url: 'BloquearDesbloquearRevisionOtrosCentrosMedicos',
                            data: {
                                xid_ficha: itemData.XID_FICHA_EXAMEN
                            },
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                desbloqObject();
                                console.log(data);
                                if (!data.rpta) {
                                    bootbox.alert(data.errores);
                                } else {
                                    bootbox.alert(data.errores);
                                    cargarGrid();
                                }
                            }
                        });
                    }
                });
            }
        }
    });

    $("#grid").on("click", ".k-grid-Remover-DM", function (e) {
        e.preventDefault();
        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {
            if (itemData.FLG_REVISADO_EXAM) {
                bootbox.confirm("¿Estas seguro que desea eliminar la Dispensa Médica a este paciente? Esta acción no se puede revertir", function (result) {
                    if (result) {
                        $.ajax({
                            url: 'RetirarDM',
                            data: {
                                xid_ficha: itemData.XID_FICHA_EXAMEN
                            },
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                desbloqObject();
                                console.log(data);
                                if (!data.rpta) {
                                    bootbox.alert(data.errores);
                                } else {
                                    bootbox.alert(data.errores);
                                    cargarGrid();
                                }
                            }
                        });
                    }
                });
            }
            else {
                bootbox.alert("El paciente no cuenta con Dispensa Médica");
            }
        }
    });

    $("#grid").on("click", ".k-grid-Eliminar", function (e) {
        e.preventDefault();
        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {
            bootbox.confirm("¿Estas seguro que desea eliminar la Ficha de este paciente? Esta acción no se puede revertir", function (result) {
                if (result) {
                    $.ajax({
                        url: 'EliminarFicha',
                        data: {
                            xid_ficha: itemData.XID_FICHA_EXAMEN,
                            xid_pers_jur_centro_med: itemData.XID_PERS_JUR_CENTRO_MED
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            desbloqObject();
                            console.log(data);
                            if (!data.rpta) {
                                bootbox.alert(data.errores);
                            } else {
                                bootbox.alert(data.errores);
                                cargarGrid();
                            }
                        }
                    });
                }
            });
        }
    });
});

function cargarGrid() {
    $("#grid").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/FichaExamen/ListaFicha",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    In_Xid_Pers_Jur_Centro_Med: $('#XID_PERS_JUR_CENTRO_MED').val(),
                    In_Id_Centro_Medico: $('#ID_TIPO_CENTRO_MEDICO').val(),
                    In_Nombre: $('#NOMBRE').val(),
                    In_Apellido_Paterno: $('#APELLIDO_PATERNO').val(),
                    In_Apellido_Materno: $('#APELLIDO_MATERNO').val(),
                    In_Id_Tipo_Documento: $('#ID_TIPO_DOCUMENTO').val(),
                    In_Numero_Documento: $('#NUMERO_DOCUMENTO').val(),
                    In_Fecha_Inicio: $('#TXT_FECHA_INI').val(),
                    In_Fecha_Fin: $('#TXT_FECHA_FIN').val(),
                    In_Id_Tipo_Motivo_Eva_Lic: $('#ID_TIPO_MOTIVO_EVA_LIC').val(),
                    In_Flg_Apto: $('#FLG_APTO').val(),
                    In_Flg_Perfil_Medico_Evaluador: $("#FLG_PERFIL_MEDICO_EVALUADOR").val(),
                    In_Flg_Perfil_Medico_Auditor: $("#FLG_PERFIL_MEDICO_AUDITOR").val(),
                    In_Flg_Perfil_Medico_Dgac: $("#FLG_PERFIL_MEDICO_DGAC").val(),
                    In_Flg_Registros_De_Hoy: VerRegistrosDeHoy,
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_Lista",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_FICHA_EXAMEN: { type: "string" },
                    XID_PERS_JUR_CENTRO_MED: { type: "string" },
                    NOMBRE: { type: "string" },
                    DESC_FECHA_EXAMEN: { type: "string" },
                    CENTRO_MEDICO: { type: "string" },
                    HISTORIA_CLINICA: { type: "string" },
                    EVAL_NRO_FICHA: { type: "string" },
                    RESULTADO: { type: "string" },
                    FLG_FICHA_INCOMPLETA: { type: "bolean" },
                    FLG_CALIFICADO: { type: "bolean" },
                    FLG_EVALUACION_MAS_RECIENTE: { type: "bolean" },
                    FLG_DISPENSA_MEDICA: { type: "bolean" },
                    FLG_REVISADO_EXAM: { type: "bolean" },
                    FLG_REVISADO_EVAL: { type: "bolean" },
                    FLG_PERFIL_MEDICO_EVALUADOR: { type: "bolean" },
                    FLG_PERFIL_MEDICO_AUDITOR: { type: "bolean" },
                    FLG_PERFIL_MEDICO_DGAC: { type: "bolean" },
                    FLG_PERMIT_REV_OTRO_CENTRO_MED: { type: "bolean" }
                },
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#grid").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_FICHA_EXAMEN",
                title: "XID_FICHA_EXAMEN",
                hidden: true
            }, {
                field: "FLG_FICHA_INCOMPLETA",
                title: "FLG_FICHA_INCOMPLETA",
                hidden: true
            }, {
                field: "XID_PERS_JUR_CENTRO_MED",
                title: "XID_PERS_JUR_CENTRO_MED",
                hidden: true
            }, {
                field: "FLG_PERFIL_MEDICO_EVALUADOR",
                title: "FLG_PERFIL_MEDICO_EVALUADOR",
                hidden: true
            }, {
                field: "FLG_PERFIL_MEDICO_AUDITOR",
                title: "FLG_PERFIL_MEDICO_AUDITOR",
                hidden: true
            }, {
                field: "FLG_PERFIL_MEDICO_DGAC",
                title: "FLG_PERFIL_MEDICO_DGAC",
                hidden: true
            }, {
                field: "FLG_EVALUACION_MAS_RECIENTE",
                title: "FLG_EVALUACION_MAS_RECIENTE",
                hidden: true
            }, {
                field: "FLG_PERMIT_REV_OTRO_CENTRO_MED",
                title: "FLG_PERMIT_REV_OTRO_CENTRO_MED",
                hidden: true
            }, {
                field: "FLG_DISPENSA_MEDICA",
                title: "FLG_DISPENSA_MEDICA",
                hidden: true
            }, {
                field: "NOMBRE",
                title: "NOMBRES Y/O APELLIDOS",
                width: "350px"
            }, {
                field: "DESC_FECHA_EXAMEN",
                title: "FECHA<br>EXAMEN",
                width: "110px"
            }, {
                field: "CENTRO_MEDICO",
                title: "HOSPITAL",
                width: "250px"
            }, {
                field: "HISTORIA_CLINICA",
                title: "HISTORIA<br>CLINICA",
                width: "110px"
            }, {
                field: "EVAL_NRO_FICHA",
                title: "NRO. FICHA",
                width: "110px"
            }, {
                field: "RESULTADO",
                title: "RESULTADO",
                width: "120px"
            }, {
                field: "FLG_REVISADO_EXAM",
                title: "REVISADO<br>MED. EXAM",
                template: "<div align=center><input type='checkbox' #= FLG_REVISADO_EXAM ? 'checked' : '' # disabled/></div>",
                width: "110px"
            }, {
                field: "FLG_REVISADO_EVAL",
                title: "REVISADO<br>MED. EVAL",
                template: "<div align=center><input type='checkbox' #= FLG_REVISADO_EVAL ? 'checked' : '' # disabled/></div>",
                width: "110px"
            }, {
                field: "FLG_CALIFICADO",
                title: "CALIFICADO",
                template: "<div align=center><input type='checkbox' #= FLG_CALIFICADO ? 'checked' : '' # disabled/></div>",
                width: "115px"
            }, {
                title: "ACCIONES",
                template: ` <div align=center>
                                <a class='btn btn-default btn-xs k-grid-Visualizar' data-toggle='tooltip' data-placement='bottom' title='VISUALIZAR FICHA' data-original-title='Visualizar Ficha'><span class='fa fa-eye fa-2x'></span></a>
                                #if (FLG_CALIFICADO == true) {#
                                     <a class='btn btn-primary btn-xs k-grid-RptFichaExamen' data-toggle='tooltip' data-placement='bottom' title='VER REPORTE' data-original-title='Ver Reporte Ficha'><span class='fa fa-file-text fa-2x'></span></a>
                                #}#
                                #if (FLG_PERFIL_MEDICO_EVALUADOR == true && FLG_REVISADO_EXAM == true && FLG_CALIFICADO == false) {#
                                    <a class='btn btn-primary btn-xs k-grid-Descalificar' data-toggle='tooltip' data-placement='bottom' title='DESCALIFICAR FICHA' data-original-title='Descalificar Ficha'><span class='fa fa-undo fa-2x'></span></a>
                                #}#
                                #if (FLG_PERFIL_MEDICO_DGAC == true) {#
                                    #if (FLG_FICHA_INCOMPLETA != true) {#
                                        <a class='btn btn-primary btn-xs k-grid-Descalificar' data-toggle='tooltip' data-placement='bottom' title='DESCALIFICAR FICHA' data-original-title='Descalificar Ficha'><span class='fa fa-undo fa-2x'></span></a>
                                    #}#
                                    #if (FLG_EVALUACION_MAS_RECIENTE == true && FLG_CALIFICADO == true) {#
                                        #if (RESULTADO == 'NO APTO' && FLG_PERMIT_REV_OTRO_CENTRO_MED == false) {#
                                            <a class='btn btn-primary btn-xs k-grid-BloquearDesbloquearRevisionOtrosCentrosMedicos' data-toggle='tooltip' data-placement='bottom' title='DESBLOQUEAR EVALUACION EN OTROS CENTROS MEDICOS' data-original-title='Desbloquear evaluación en otros centros médicos'><span class='fa fa-unlock fa-2x'></span></a>
                                        #} else {#
                                            #if (RESULTADO == 'NO APTO' && FLG_PERMIT_REV_OTRO_CENTRO_MED == true) {#
                                                <a class='btn btn-primary btn-xs k-grid-BloquearDesbloquearRevisionOtrosCentrosMedicos' data-toggle='tooltip' data-placement='bottom' title='BLOQUEAR EVALUACION EN OTROS CENTROS MEDICOS' data-original-title='Bloquear evaluación en otros centros médicos'><span class='fa fa-lock fa-2x'></span></a>
                                            #}#
                                        #}#
                                        #if (FLG_DISPENSA_MEDICA == true) {#
                                             <a class='btn btn-primary btn-xs k-grid-Remover-DM' data-toggle='tooltip' data-placement='bottom' title='ELIMINAR DISPENSA MEDICA' data-original-title='Eliminar Dispensa Medica'><span class='fa fa-times fa-2x'></span></a>
                                        #}#
                                    #}#
                                    <a class='btn btn-primary btn-xs k-grid-Eliminar' data-toggle='tooltip' data-placement='bottom' title='ELIMINAR FICHA' data-original-title='Eliminar Ficha'><span class='fa fa-trash fa-2x'></span></a>
                                #}#
                            </div>`,
                width: "180px"
            }]
    }).data("kendoGrid");
}

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#TXT_FECHA_INI").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#TXT_FECHA_INI").parents("span").addClass("valError");
        objData.push({ "TXT_FECHA_INI": [{ ErrorMessage: "Debe ingresar una fecha de expedición inicial valida" }] })
    }
    if ($("#TXT_FECHA_FIN").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#TXT_FECHA_FIN").parents("span").addClass("valError");
        objData.push({ "TXT_FECHA_FIN": [{ ErrorMessage: "Debe ingresar una fecha expedición final valida" }] })
    }
    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede realizar la búsqueda</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }
    return flg;
}

function validFecha() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#TXT_FECHA_INI").data("kendoDatePicker").value() > $("#TXT_FECHA_FIN").data("kendoDatePicker").value()) {
        flg = false;
        $("#TXT_FECHA_FIN").parents("span").addClass("valError");
        objData.push({ "TXT_FECHA_FIN": [{ ErrorMessage: "La fecha de expedición inicial no dene ser menor que la fecha expedición inicial" }] })
    }
    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede realizar la búsqueda</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }
    return flg;
}

function limpiarDatos() {
    var fechahoy = new Date();
    var primerDia = new Date(fechahoy.getFullYear(), fechahoy.getMonth(), 1);
    var ultimoDia = new Date(fechahoy.getFullYear(), fechahoy.getMonth() + 1, 0);
    $("#TXT_FECHA_INI").data("kendoDatePicker").value(primerDia);
    $("#TXT_FECHA_FIN").data("kendoDatePicker").value(ultimoDia);
    $("#ID_TIPO_CENTRO_MEDICO").data("kendoComboBox").value('');
    $('#NOMBRE').val('')
    $('#APELLIDO_PATERNO').val('');
    $('#APELLIDO_MATERNO').val('');
    $('#ID_TIPO_DOCUMENTO').data("kendoComboBox").value('');
    $("#NUMERO_DOCUMENTO").val('');
    $("#ID_TIPO_MOTIVO_EVA_LIC").data("kendoComboBox").value('');
    $("#FLG_APTO").data("kendoComboBox").value('');
}