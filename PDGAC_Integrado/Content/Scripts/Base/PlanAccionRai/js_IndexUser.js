$(function () {

    $(".clsfechaI").css("width", "100%").kendoDatePicker();
    $(".clsfechaF").css("width", "100%").kendoDatePicker();

    $("#FECHA_PLAN_ACCION").css("width", "100%").kendoDatePicker({
        min: new Date(new Date().getFullYear(), 0, 1),
        max: new Date(),
        change: function (e) {

            var selectedDate = e.sender.value();

            $("#tblData tr.recorrerfila").each(function (index, element) {

                var ident = $(this).attr("identificador");

                var fechaPickerInicial = $("#txtFechaI_" + ident).data("kendoDatePicker");
                fechaPickerInicial.value(null);
                fechaPickerInicial.min(selectedDate);
                //fechaPickerInicial.max(new Date());

                var fechaPickerFinal = $("#txtFechaF_" + ident).data("kendoDatePicker");
                fechaPickerFinal.value(null);
                fechaPickerFinal.min(selectedDate);
                //fechaPickerFinal.max(new Date());

            });


        }
    });

    $("#signature").jSignature({
        width: "100%",
        height: "100%",
        color: "#000000",
        lineWidth: 3,
        "background-color": "#BDBDBD"
    });

    //CargargridPlanAccion();
    CargargridBandeja();

    $("#agregarFila").click(function () {
        addNuevaFila();
    });

    $("#saveFila").click(function () {
        if (tramiteFinalizadoFO()) {
            bootbox.alert("El proceso ha finalizado.");
        } else {
            if (!verificarSituacionFO()) {
                bootbox.alert("Debe esperar la respuesta de la DGAC.");
            } else {
                if (validaDatos()) {
                    if (validarCamposVacios()) {
                        saveDatos();
                    }
                }
            }
        }
       

    });

    $(".btnResetFirma").click(function () {
        $('#signature').jSignature('clear');
        $('#FLG_EDITAR').val('0');
    });

    $("#btnAddRespuesta").on("click", function (e) {
        if (tramiteFinalizadoFO()) {
            bootbox.alert("El proceso ha finalizado.");
        } else {
            if (!verificarSituacionFO()) {
                bootbox.alert("Debe esperar la respuesta de la DGAC.");
            } else {
                modalAjaxRequestGet("/PlanAccionRai/addRespuesta", "", "", "");
            }
        }

    });

    $("#btnActualizar").on("click", function (e) {
        e.preventDefault();

        var Id_Notificacion = $("#XID_NOTIFICACION_RAI").val();


        $.ajax({
            dataType: "json",
            url: "/PlanAccionRai/ConsultarRecepcion?Id_Notificacion=" + Id_Notificacion,
            success: function (data) {
                CargargridBandeja();

            }
        });

    });

    $(".btnPDF").on("click", function (e) {
        e.preventDefault();

        var Index = $(this).data("numero");

        var strRuta = "/PlanAccionRai/DescargarRai?"
        strRuta += "Index=" + Index;

        window.open(strRuta);

    });

    $("#btnEditarPlan").click(function (e) {

        if (verificarPlanAccion()) {
            bootbox.alert("Aún no ha generado el Plan de Acción RAI.");
        } else {
            editPlanAccion();
        }
        

    });

});

function editPlanAccion() {
        
    var Id_Notificacion = $("#XID_NOTIFICACION_RAI").val();


    $.ajax({
        dataType: "json",
        url: "/PlanAccionRai/GetPlanAccionRai",
        data: {
            XID_NOTIFICACION_RAI: Id_Notificacion
        },
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            var datos = data.dato;
            
            $('#FLG_EDITAR').val('1');
            $('#FECHA_PLAN_ACCION').val(datos.FECHA_PLAN);
            $('#DESCRIPCION').val(datos.DESCRIPCION);
            $('#NORMA_AFECTADA').val(datos.NORMA_AFECTADA);
            if (datos.CADENA_FIRMA && datos.CADENA_FIRMA !== "") {
                $('#signature').jSignature("reset");
                $('#signature').jSignature("setData", datos.CADENA_FIRMA);

            }

            $('#PERSONA').val(datos.PERSONA);

            $("#FECHA_PLAN_ACCION").kendoDatePicker();


            $("#tblData").find(".recorrerfila").remove();

            $.each(datos.l_T_GEND_PLAN_ACCION_RAI, function (index, item) {
                var identificador = index + 1;

                var archivosHTML = "";

                var archivosRelacionados = datos.l_T_GEND_ARCHIVO_PLAN_ACCION_RAI.filter(function (archivo) {
                    return archivo.ID_DET_PLAN_ACCION_RAI === item.ID_DET_PLAN_ACCION_RAI;
                });

                if (archivosRelacionados.length > 0) {
                    archivosHTML = `<td><label id="archivosLabel_${identificador}">`;
                    $.each(archivosRelacionados, function (i, archivo) {
                        archivosHTML += `<div data-idarchivo="${archivo.ID_ARCHIVO_PLAN_ACCION_RAI}" >`;
                        archivosHTML += `
                            ${archivo.DESCRIPCION}
                            <button type="button" class="btn btn-xs btn-danger">X</button>`;
                        archivosHTML += "</div>";
                    });
                    archivosHTML += `
                        <br><input type="file" class="form-control" multiple="multiple" id="txtFile_${identificador}" name="txtFile_${identificador}" />
                        `;
                    archivosHTML += "</label></td>";

                } else {
                    archivosHTML = `
                        <td>
                            <input type="file" class="form-control" multiple="multiple" id="txtFile_${identificador}" name="txtFile_${identificador}" />
                        </td>`;
                }


                var fila = `
                        <tr class='recorrerfila' identificador='${identificador}'>
                            <td style='display:none;'>
                                <input type='text' class='form-control' id='txtDetalle_${identificador}' name='txtDetalle_${identificador}' value='${item.XID_DET_PLAN_ACCION_RAI || ""}'  />
                            </td>
                            <td>${identificador}</td>
                            <td>
                                <textarea class='form-control' rows='3' id='txtAnalisis_${identificador}' name='txtAnalisis_${identificador}' maxlength='4000' >${item.CAUSAS || ""}</textarea>
                            </td>
                            <td>
                                <textarea class='form-control' rows='3' id='txtMedidas_${identificador}' name='txtMedidas_${identificador}' maxlength='4000'>${item.MEDIDAS || ""}</textarea>
                            </td>
                            <td>
                                <input type='text' class='form-control clsfechaI' id='txtFechaI_${identificador}' name='txtFechaI_${identificador}' value='${item.FECHA_INICIO_PLAN || ""}' autocomplete='off' />
                            </td>
                            <td>
                                <input type='text' class='form-control clsfechaF' id='txtFechaF_${identificador}' name='txtFechaF_${identificador}' value='${item.FECHA_TERMINO_PLAN || ""}' autocomplete='off' />
                            </td>
                            ${archivosHTML}
                            <td>
                                <textarea class='form-control' rows='3' id='txtResponsable_${identificador}' name='txtResponsable_${identificador}' maxlength='150'>${item.RESPONSABLE || ""}</textarea>
                            </td>
                            <td>
                                <button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfila('${identificador}')>
                                    <span class='glyphicon glyphicon-trash'></span>
                                </button>
                            </td>
                        </tr>
                    `;

                $("#tblData").append(fila);


                $("#txtFechaI_" + identificador).kendoDatePicker({
                    value: item.FECHA_INICIO_PLAN,
                    min: $("#FECHA_PLAN_ACCION").data("kendoDatePicker").value(),
                });

                $("#txtFechaF_" + identificador).kendoDatePicker({
                    value: item.FECHA_TERMINO_PLAN,
                    min: $("#FECHA_PLAN_ACCION").data("kendoDatePicker").value(),
                });


            });

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });

}

var archivosSeleccionadosGlobal = [];
var nombresArchivosGlobal = [];

function addNuevaFila() {

    var objDataAjax = [];

    $("#tblData tr.recorrerfila").each(function (index, element) {


        var ident = $(this).attr("identificador");
        var flg_archivo = false;
        var idx = $("#txtDetalle_" + ident).val() || "0";
        var nombresArchivos = [];

        var label = $("#archivosLabel_" + ident);
        if (label.length) {           
            var divs = label.find("div[data-idarchivo]");
            divs.each(function () {
                var idArchivo = $(this).data("idarchivo"); 
                var nombreArchivo = $(this).contents().filter(function () {
                    return this.nodeType === Node.TEXT_NODE; 
                }).text().trim();

                if (nombreArchivo) {

                    nombresArchivosGlobal = nombresArchivosGlobal.filter(function (archivo) {
                        return archivo.idx !== idArchivo && archivo.idx !== "0";
                    });

                    nombresArchivos.push({
                        archivo: nombreArchivo,
                        idx: idArchivo || "0"
                    });
                    nombresArchivosGlobal.push({
                        archivo: nombreArchivo,
                        identificador: ident,
                        idx: idArchivo || "0"
                    });
                }
            });
        }

        var archivosSeleccionados = $(element).find("#txtFile_" + ident)[0];
        if (archivosSeleccionados && archivosSeleccionados.files.length > 0) {
            for (var i = 0; i < archivosSeleccionados.files.length; i++) {
                var archivoNuevo = archivosSeleccionados.files[i];
                                
                if (!archivosSeleccionadosGlobal.some(function (archivo) {
                    return archivo.archivo.name === archivoNuevo.name && archivo.identificador === ident;
                })) {
                    archivosSeleccionadosGlobal.push({
                        archivo: archivoNuevo,
                        identificador: ident,
                        idx: "0"
                    });

                    nombresArchivosGlobal.push({
                        archivo: archivoNuevo.name,
                        identificador: ident,
                        idx: "0"
                    });

                    nombresArchivos.push({
                        archivo: archivoNuevo.name,
                        idx: "0"
                    });
                    
                }
            }
        }

        
        console.log("Archivos seleccionados en fila " + ident + ": ", nombresArchivos);

        var datos = {
            XID_DET_PLAN_ACCION_RAI: $(element).find("#txtDetalle_" + ident).val(),
            IDENTIFICADOR: ident,
            MEDIDAS: $(element).find("#txtMedidas_" + ident).val(),
            CAUSAS: $(element).find("#txtAnalisis_" + ident).val(),
            FECHA_INICIO: $(element).find("#txtFechaI_" + ident).val(),
            FECHA_TERMINO: $(element).find("#txtFechaF_" + ident).val(),
            RESPONSABLE: $(element).find("#txtResponsable_" + ident).val(),
            ARCHIVO: nombresArchivos
        }

        objDataAjax.push(datos);
    });
    console.log(objDataAjax);
    console.log("Lista global de archivos completos: ", archivosSeleccionadosGlobal);
    console.log("Lista global de nombres de archivos: ", nombresArchivosGlobal);

    $("#tblData tr.recorrerfila").remove();

    $.each(objDataAjax, function (index, item) {

        var nFilas = $("#tblData tr.recorrerfila").length + 1;

        var archivosHTML = '';

        

        if (item.ARCHIVO.length > 0) {
            archivosHTML = `<td><label id="archivosLabel_${item.IDENTIFICADOR}">`;
            $.each(item.ARCHIVO, function (i, archivo) {
                archivosHTML += `<div data-idarchivo="${archivo.idx}" >`;
                archivosHTML += `
                            ${archivo.archivo}`;
                            //<button type="button" class="btn btn-xs btn-danger" onclick="eliminarArchivo(${item.IDENTIFICADOR}, '${archivo.archivo}')">X</button><br>`;
                archivosHTML += "</div>";
            });
            //archivosHTML += `
            //            <br><input type="file" class="form-control" multiple="multiple" id="txtFile_${item.IDENTIFICADOR}" name="txtFile_${item.IDENTIFICADOR}" />
            //            `;
            archivosHTML += "</label></td>";

        } else {
            archivosHTML = `
                        <td>
                            <input type="file" class="form-control" multiple="multiple" id="txtFile_${item.IDENTIFICADOR}" name="txtFile_${item.IDENTIFICADOR}" />
                        </td>`;
        }

        


        var data = "<tr class='recorrerfila' identificador='" + item.IDENTIFICADOR + "'    >"
            + "<td style='display:none;'><input type='text' class='form-control' id='txtDetalle_" + item.IDENTIFICADOR + "' name='txtDetalle_" + item.IDENTIFICADOR + "' value='" + item.XID_DET_PLAN_ACCION_RAI + "' /></td>"
            + "<td>" + nFilas + "</td>"
            + "<td><textarea class='form-control' rows='3' id='txtAnalisis_" + item.IDENTIFICADOR + "' name = 'txtAnalisis_" + item.IDENTIFICADOR + "' maxlength='4000' >" + item.CAUSAS + "</textarea></td>"
            + "<td><textarea class='form-control' rows='3' id='txtMedidas_" + item.IDENTIFICADOR + "' name = 'txtMedidas_" + item.IDENTIFICADOR + "' maxlength='4000'>" + item.MEDIDAS + "</textarea></td>"
            + "<td><input type='text' class='form-control clsfechaI' id='txtFechaI_" + item.IDENTIFICADOR + "' name='txtFechaI_" + item.IDENTIFICADOR + "'  value='" + item.FECHA_INICIO + "' autocomplete='off' /></td>"
            + "<td><input type='text' class='form-control clsfechaF' id='txtFechaF_" + item.IDENTIFICADOR + "' name='txtFechaF_" + item.IDENTIFICADOR + "'  value='" + item.FECHA_TERMINO + "' autocomplete='off' /></td>"
            + archivosHTML
            + "<td><textarea class='form-control' rows='3' id='txtResponsable_" + item.IDENTIFICADOR + "' name = 'txtResponsable_" + item.IDENTIFICADOR + "' maxlength='150'>" + item.RESPONSABLE + "</textarea></td>"
            + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfila('" + item.IDENTIFICADOR + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
            + "</tr>";

        $("#tblData").append(data);
        $("#txtFechaI_" + item.IDENTIFICADOR).css("width", "100%").kendoDatePicker();
        $("#txtFechaF_" + item.IDENTIFICADOR).css("width", "100%").kendoDatePicker();

        var fecha_plan = $("#FECHA_PLAN_ACCION").data("kendoDatePicker").value();

        var fechaPickerInicial = $("#txtFechaI_" + item.IDENTIFICADOR).data("kendoDatePicker");
        fechaPickerInicial.value(item.FECHA_INICIO);
        fechaPickerInicial.min(fecha_plan);
        
        var fechaPickerFinal = $("#txtFechaF_" + item.IDENTIFICADOR).data("kendoDatePicker");
        fechaPickerFinal.value(item.FECHA_TERMINO);
        fechaPickerFinal.min(fecha_plan);
        

    });

    var nFilas = $("#tblData tr.recorrerfila").length + 1;
    console.log(nFilas);

    var maxIdentificador = getMaxIdentificador();
    var nextIdentificador = maxIdentificador + 1;

    var data = "<tr class='recorrerfila' identificador='" + nextIdentificador + "'    >"
        + "<td style='display:none;'><input type='text' class='form-control' id='txtDetalle_" + nextIdentificador + "' name='txtDetalle_" + nextIdentificador + "' /></td>"
        + "<td>" + nFilas + "</td>"
        + "<td><textarea class='form-control' rows='3' id='txtAnalisis_" + nextIdentificador + "' name = 'txtAnalisis_" + nextIdentificador + "' maxlength='4000'></textarea></td>"
        + "<td><textarea class='form-control' rows='3' id='txtMedidas_" + nextIdentificador + "' name = 'txtMedidas_" + nextIdentificador + "' maxlength='4000'></textarea></td>"
        + "<td><input type='text' class='form-control clsfechaI' id='txtFechaI_" + nextIdentificador + "' name='txtFechaI_" + nextIdentificador + "' autocomplete='off' /></td>"
        + "<td><input type='text' class='form-control clsfechaF' id='txtFechaF_" + nextIdentificador + "' name='txtFechaF_" + nextIdentificador + "' autocomplete='off' /></td>"
        + "<td><input type='file' class='form-control' multiple = 'multiple' id='txtFile_" + nextIdentificador + "' name='txtFile_" + nextIdentificador + "'  /></td>"
        + "<td><textarea class='form-control' rows='3' id='txtResponsable_" + nextIdentificador + "' name = 'txtResponsable_" + nextIdentificador + "' maxlength='150'></textarea></td>"
        + "<td><button type='button' id='btnEliminar' class='btn btn-default btn-xs' data-toggle='tooltip' data-placement='top' title='Eliminar Registro' onclick=eliminarfila('" + nextIdentificador + "') > <span class='glyphicon glyphicon-trash'></span></button></td>"
        + "</tr>";

    $("#tblData").append(data);
    $("#txtFechaI_" + nextIdentificador).css("width", "100%").kendoDatePicker();
    $("#txtFechaF_" + nextIdentificador).css("width", "100%").kendoDatePicker();

    var fecha_plan = $("#FECHA_PLAN_ACCION").data("kendoDatePicker").value();

    var fechaPickerInicial = $("#txtFechaI_" + nextIdentificador).data("kendoDatePicker");
    fechaPickerInicial.value(null);
    fechaPickerInicial.min(fecha_plan);

    var fechaPickerFinal = $("#txtFechaF_" + nextIdentificador).data("kendoDatePicker");
    fechaPickerFinal.value(null);
    fechaPickerFinal.min(fecha_plan);

}


function eliminarfila(ident) {

    
    $("tr[identificador='" + ident + "']").remove();

    archivosSeleccionadosGlobal = archivosSeleccionadosGlobal.filter(function (archivo) {
        return archivo.identificador !== ident;
    });

    nombresArchivosGlobal = nombresArchivosGlobal.filter(function (archivo) {
        return archivo.identificador !== ident;
    });
        
    $("#tblData tr.recorrerfila").each(function (index) {
        $(this).find("td:nth-child(2)").text(index + 1);
    });

}



$(document).on('click', '.btn-danger', function (e) {
    //e.stopPropagation();
    e.preventDefault();

    
    var divSeleccionado = $(e.target).closest('div');
    var idArchivo = divSeleccionado.data('idarchivo');

    archivosSeleccionadosGlobal = archivosSeleccionadosGlobal.filter(function (archivo) {
        return archivo.idx !== idArchivo;
    });

    nombresArchivosGlobal = nombresArchivosGlobal.filter(function (archivo) {
        return archivo.idx !== idArchivo;

    });
    console.log("ID del archivo seleccionado: " + idArchivo);
    console.log("Div seleccionado:", divSeleccionado);

    
    divSeleccionado.remove();
});

function getMaxIdentificador() {
    var maxIdentificador = 0;
    $("#tblData tr.recorrerfila").each(function () {
        var identificador = parseInt($(this).attr("identificador"));
        if (!isNaN(identificador) && identificador > maxIdentificador) {
            maxIdentificador = identificador;
        }
    });
    return maxIdentificador;
}


function saveDatos() {

    var formData = new FormData();

    $("#tblData tr.recorrerfila").each(function (index, element) {
        var ident = $(this).attr("identificador");


        var nombresArchivos = [];


        var label = $("#archivosLabel_" + ident);
        if (label.length) {
            
            var divs = label.find("div[data-idarchivo]");
            divs.each(function () {
                var idArchivo = $(this).data("idarchivo");
                var nombreArchivo = $(this).contents().filter(function () {
                    return this.nodeType === Node.TEXT_NODE;
                }).text().trim();

                if (nombreArchivo) {

                    nombresArchivosGlobal = nombresArchivosGlobal.filter(function (archivo) {
                        return archivo.idx !== idArchivo && archivo.idx !== "0";
                    });

                    nombresArchivos.push(nombreArchivo);
                    nombresArchivosGlobal.push({
                        archivo: nombreArchivo,
                        identificador: ident,
                        idx: idArchivo || "0"
                    });
                }
            });
        }


        var archivosSeleccionados = $(element).find("#txtFile_" + ident)[0];
        if (archivosSeleccionados && archivosSeleccionados.files.length > 0) {
            for (var i = 0; i < archivosSeleccionados.files.length; i++) {
                var archivoNuevo = archivosSeleccionados.files[i];

                
                if (!archivosSeleccionadosGlobal.some(function (archivo) {
                    return archivo.archivo.name === archivoNuevo.name && archivo.identificador === ident;
                })) {
                    archivosSeleccionadosGlobal.push({
                        archivo: archivoNuevo, 
                        identificador: ident,
                        idx: 0
                    });

                    
                    nombresArchivosGlobal.push({
                        archivo: archivoNuevo.name, 
                        identificador: ident,
                        idx: 0
                    });

                    nombresArchivos.push(archivoNuevo.name); 
                }
            }
        }

        
       

        formData.append("detalle[" + index + "].XID_DET_PLAN_ACCION_RAI", $(element).find("#txtDetalle_" + ident).val());
        formData.append("detalle[" + index + "].IDENTIFICADOR", ident);
        formData.append("detalle[" + index + "].MEDIDAS", $(element).find("#txtMedidas_" + ident).val());
        formData.append("detalle[" + index + "].CAUSAS", $(element).find("#txtAnalisis_" + ident).val());
        formData.append("detalle[" + index + "].FECHA_INICIO", $(element).find("#txtFechaI_" + ident).val());
        formData.append("detalle[" + index + "].FECHA_TERMINO", $(element).find("#txtFechaF_" + ident).val());
        formData.append("detalle[" + index + "].RESPONSABLE", $(element).find("#txtResponsable_" + ident).val());


    });

    var signatureData = $("#signature").jSignature("getData", "image");
    var fecha_plan = $("#FECHA_PLAN_ACCION").data("kendoDatePicker").value();


    formData.append("cabecera.XID_NOTIFICACION_RAI", $("#XID_NOTIFICACION_RAI").val());
    formData.append("cabecera.XID_PLAN_ACCION_RAI", $("#XID_PLAN_ACCION_RAI").val());
    formData.append("cabecera.ID_PERSONA_JRUIDICA", $("#o_T_GENM_SUCESO_NO_ID_PERSONA_JURIDICA").val());
    formData.append("cabecera.RAZON_SOCIAL", $("#divRazonSocial").text());
    formData.append("cabecera.DESCRIPCION", $("#DESCRIPCION").val());
    formData.append("cabecera.NORMA_AFECTADA", $("#NORMA_AFECTADA").val());
    formData.append("cabecera.CADENA_FIRMA", signatureData[1]);
    formData.append("cabecera.PERSONA", $("#PERSONA").val());
    formData.append("cabecera.FECHA_PLAN_ACCION", $("#FECHA_PLAN_ACCION").val());

    console.log("Lista global de archivos completos: ", archivosSeleccionadosGlobal);
    console.log("Lista global de nombres de archivos: ", nombresArchivosGlobal);

    nombresArchivosGlobal = nombresArchivosGlobal.filter(function (nombreArchivo) {
        return !archivosSeleccionadosGlobal.some(function (archivoGlobal) {
            return archivoGlobal.archivo.name === nombreArchivo.archivo && archivoGlobal.identificador === nombreArchivo.identificador;
        });
    });
    console.log("Lista global de nombres de archivos: ", nombresArchivosGlobal);

    var archivosPorIdentificador = {};

    for (var i = 0; i < archivosSeleccionadosGlobal.length; i++) {
        var identificador = archivosSeleccionadosGlobal[i].identificador;
        var archivo = archivosSeleccionadosGlobal[i].archivo;
                
        if (!archivosPorIdentificador[identificador]) {
            archivosPorIdentificador[identificador] = [];
        }

        archivosPorIdentificador[identificador].push(archivo);
    }

    Object.keys(archivosPorIdentificador).forEach(function (identificador) {
        archivosPorIdentificador[identificador].forEach(function (archivo) {
            formData.append("archivos[" + identificador + "]", archivo);
        });
    });

    console.log("Archivos agrupados: ", archivosPorIdentificador);

    var nombresArchivosGlobalJSON = JSON.stringify(nombresArchivosGlobal);
    formData.append("nombresArchivosGlobal", nombresArchivosGlobalJSON);

    
    $.ajax({
        datatype: 'json',
        url: '/PlanAccionRai/SavePlanAccionUser',
        type: 'POST',
        contentType: false,
        processData: false,
        data: formData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
                desbloqObject();
                return;
            } 
            console.log("/PlanAccionRai/IndexUser?Index=" + $("#XID_NOTIFICACION_RAI").val())
            bootbox.alert({
                title: "Notificación de Plan Acción",
                message: '<h4 class="text-center">' +
                    '<i class="fa fa-check-circle-o fa-4x text-success"></i>' +
                    '<br /><br />' +
                    data.errores +
                    '</h4>',
                callback: function () {
                    window.location = "/PlanAccionRai/IndexUser?Index=" + $("#XID_NOTIFICACION_RAI").val();
                }
            });
            
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();

    });
    
}

function CargargridPlanAccion() {
    $("#gridPlanAccion").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PlanAccionRai/ListarPlanAccion"
            },
            parameterMap: function (options, operation) {
                return {
                    Index: $("#XID_NOTIFICACION_RAI").val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "l_Data",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_PLAN_ACCION_RAI: { type: "string" },
                    FECHA_PLAN: { type: "string" },
                    NUM_ANO_PLAN: { type: "string" },
                    XID_FILE_PLAN_ACCION_RAI: { type: "string" },
                    FLG_ACTIVO: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridPlanAccion").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        columnResizeHandleWidth: 10,
        resizable: true,
        selectable: "simple",
        columns: [
            {
                field: "XID_PLAN_ACCION_RAI",
                title: "XID_PLAN_ACCION_RAI",
                hidden: true
            }, {
                field: "FLG_ACTIVO",
                title: "FLG_ACTIVO",
                hidden: true
            }, {
                field: "NUM_ANO_PLAN",
                title: "CÓDIGO",
                flex: 1
                //width: 100
            }, {
                field: "FECHA_PLAN",
                title: "FECHA PLAN ACCIÓN",
                flex: 1
                //width: 200
            }, {
                field: "ID_FILE_PLAN_ACCION_RAI",
                title: "ID_FILE_PLAN_ACCION_RAI",
                hidden: true
            }, {
                title: "...",
                template: "<div align=center> " +
                    "<a class='btn btn-primary btn-xs k-grid-DescargarPdf' target='_blank' href='/PlanAccionRai/_DownloadPdfPA?Index=#=ID_FILE_PLAN_ACCION_RAI#' data-toggle='tooltip' data-placement='bottom' title='Descargar Plan Acción' ><span class='glyphicon glyphicon-save'></span></a>" +
                    "# if (FLG_ACTIVO == 1) {# <a class='btn btn-success btn-xs k-grid-EnviarRespuesta' data-toggle='tooltip' data-placement='bottom' title='Enviar Respuesta' ><span class='glyphicon glyphicon-envelope'></span></a> #}  # " +
                    "</div>",
                width: 120
            }]
    });
}

function CargargridBandeja() {

    $("#gridBandeja").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PlanAccionRai/ListarBandeja",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Index: $('#XID_NOTIFICACION_RAI').val()
                });
            }
        },
        schema: {
            data: "l_Observacion",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_NOTIFICACION_RAI: { type: "string" },
                    XFECHA_RECEPCION_I: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    XFECHA_ENVIO_I: { type: "string" },
                    LOGIN_I: { type: "string" },
                    XFECHA_RECEPCION_F: { type: "string" },
                    RESPUESTA: { type: "string" },
                    XFECHA_ENVIO_F: { type: "string" },
                    LOGIN_F: { type: "string" },
                    DESC_SITUACION: { type: "string" },
                    ID_SITUACION_FO: { type: "string" },
                    NOMBRE_ARCHIVO_I: { type: "string" },
                    NOMBRE_ARCHIVO_F: { type: "string" }
                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });



    var grid = $("#gridBandeja").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        columns: [{
            title: "ENVÍOS",
            headerAttributes: {
                style: "background-color: #88ef9f;"
            },
            columns: [
                {
                    field: "XID_ENVIOS_RAI",
                    title: "XID_ENVIOS_RAI",
                    hidden: true
                }, {
                    field: "XFECHA_RECEPCION_I",
                    title: "F. RECEPCIÓN",
                    template: function (dataItem) {
                        if (dataItem.XFECHA_ENVIO_I) {
                            var fechaHora = dataItem.XFECHA_ENVIO_I.split(' ');
                            if (fechaHora.length === 2) {
                                var fecha = fechaHora[0];
                                var hora = fechaHora[1];
                                return '<div style="text-align: center;"><span class="badge badge-recepcion">' + fecha + '</span><span class="badge badge-recepcion">' + hora + '</span></div>';
                            }
                        }
                        return '';

                    },
                    width: 90,
                    headerTemplate: '<div style="text-align: center;"><div>FECHA DE</div><div>RECEPCIÓN</div></div>',
                    hidden: true
                }, {
                    field: "XFECHA_ENVIO_I",
                    title: "FECHA ENVÍO",
                    template: function (dataItem) {

                        if (dataItem.XFECHA_ENVIO_I) {
                            var fechaHora = dataItem.XFECHA_ENVIO_I.split(' ');
                            if (fechaHora.length === 2) {
                                var fecha = fechaHora[0];
                                var hora = fechaHora[1];
                                return '<div style="text-align: center;"><span class="badge badge-envio">' + fecha + '</span><span class="badge badge-envio">' + hora + '</span></div>';
                            }
                        }
                        return '';
                    },
                    width: 90,
                    headerTemplate: '<div style="text-align: center;"><div>FECHA DE</div><div>ENVÍO</div></div>'
                }, {
                    field: "DESCRIPCION",
                    title: "MENSAJE",
                    headerAttributes: {
                        style: "vertical-align: middle;"
                    },
                    attributes: {
                        style: "vertical-align: top;"
                    },
                    template: function (dataItem) {
                        return '<span class="badge badge-usuario">' + dataItem.LOGIN_I + '</span><div style="text-align: justify;">' + dataItem.DESCRIPCION + '</div>';
                    },
                    width: 200
                }, {
                    title: "<i class='fa fa-file-pdf-o' data-toggle='tooltip' data-placement='bottom' title='Archivos Adjuntos'></i>",
                    headerAttributes: {
                        style: "vertical-align: middle;"
                    },
                    template: function (dataItem) {
                        if (dataItem.NOMBRE_ARCHIVO_I) {

                            var archivos = dataItem.NOMBRE_ARCHIVO_I.split('^');
                            var enlaces = '';

                            for (var i = 0; i < archivos.length; i++) {

                                var archivoInfo = archivos[i].split('|');
                                if (archivoInfo.length === 2) {
                                    var nombreServidor = archivoInfo[0];
                                    var nombreReal = archivoInfo[1];
                                    enlaces += "<div style='text-align: center;'><a class='btn btn-default btn-xs' target='_blank' href='/PlanAccionRai/_DownloadFileMain?Index=" + nombreServidor + "' data-toggle='tooltip' data-placement='bottom' title='" + nombreReal + "'><i class='fa fa-file-pdf-o'></i></a></div> "
                                }
                            }

                            return enlaces;
                        }
                        return '';
                    },
                    width: 40
                }
            ]
        }, {
            title: "RESPUESTA DE LA COMPAÑÍA",
            headerAttributes: {
                style: "background-color: #9dbee0;"
            },
            columns: [
                {
                    field: "XFECHA_RECEPCION_F",
                    title: "F. RECEPCIÓN",
                    template: function (dataItem) {

                        if (dataItem.XFECHA_RECEPCION_F) {
                            var fechaHora = dataItem.XFECHA_RECEPCION_F.split(' ');
                            if (fechaHora.length === 2) {
                                var fecha = fechaHora[0];
                                var hora = fechaHora[1];
                                return '<div style="text-align: center;"><span class="badge badge-recepcion"">' + fecha + '</span><span class="badge badge-recepcion"">' + hora + '</span></div>';
                            }
                        }
                        return '';
                    },
                    width: 90,
                    headerTemplate: '<div style="text-align: center;"><div>FECHA DE</div><div>RECEPCIÓN</div></div>'
                }, {
                    field: "RESPUESTA",
                    title: "RESPUESTA",
                    headerAttributes: {
                        style: "vertical-align: middle;"
                    },
                    attributes: {
                        style: "vertical-align: top;"
                    },
                    template: function (dataItem) {
                        return '<span class="badge badge-usuario">' + dataItem.LOGIN_F + '</span><div style="text-align: justify;">' + dataItem.RESPUESTA + '</div>';
                    },
                    width: 200
                }, {
                    field: "XFECHA_ENVIO_F",
                    title: "FECHA ENVÍO",
                    template: function (dataItem) {

                        if (dataItem.XFECHA_ENVIO_F) {
                            var fechaHora = dataItem.XFECHA_ENVIO_F.split(' ');
                            if (fechaHora.length === 2) {
                                var fecha = fechaHora[0];
                                var hora = fechaHora[1];
                                return '<div style="text-align: center;"><span class="badge badge-envio"">' + fecha + '</span><span class="badge badge-envio"">' + hora + '</span></div>';
                            }
                        }
                        return '';

                    },
                    width: 90,
                    headerTemplate: '<div style="text-align: center;"><div>FECHA DE</div><div>ENVÍO</div></div>'
                }, {
                    title: "<i class='fa fa-file-pdf-o' data-toggle='tooltip' data-placement='bottom' title='Archivos Adjuntos'></i>",
                    headerAttributes: {
                        style: "vertical-align: middle;"
                    },
                    template: function (dataItem) {
                        if (dataItem.NOMBRE_ARCHIVO_F) {

                            var archivos = dataItem.NOMBRE_ARCHIVO_F.split('^');
                            var enlaces = '';

                            for (var i = 0; i < archivos.length; i++) {

                                var archivoInfo = archivos[i].split('|');
                                if (archivoInfo.length === 2) {
                                    var nombreServidor = archivoInfo[0];
                                    var nombreReal = archivoInfo[1];
                                    enlaces += "<div style='text-align: center;'><a class='btn btn-default btn-xs' target='_blank' href='/PlanAccionRai/_DownloadFileMain?Index=" + nombreServidor + "' data-toggle='tooltip' data-placement='bottom' title='" + nombreReal + "'><i class='fa fa-file-pdf-o'></i></a></div> "
                                }
                            }

                            return enlaces;
                        }
                        return '';
                    },
                    width: 40
                }
            ]
        }, {
            title: "ESTADO",
            columns: [
                {
                    field: "DESC_SITUACION",
                    title: "SITUACIÓN",
                    headerAttributes: {
                        style: "vertical-align: middle;"
                    },
                    template: function (dataItem) {
                        var claseCSS = '';

                        if (dataItem.ID_SITUACION_FO === "1") {
                            claseCSS = 'badge badge-tramite';

                        } else if (dataItem.ID_SITUACION_FO === "2") {
                            claseCSS = 'badge badge-derivado';
                        } else if (dataItem.ID_SITUACION_FO === "3") {
                            claseCSS = 'badge badge-recepcion';
                        } else {
                            claseCSS = 'badge badge-finalizado';
                        }
                        return '<div style="text-align: center;"><span class="' + claseCSS + '">' + dataItem.DESC_SITUACION + '</span></div>';
                    },
                    width: 90
                }
            ]
        }]


    }).data("kendoGrid");

}


function validaDatos() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    var firmaData = $("#signature").jSignature('getData', 'native');
    console.log(firmaData);

    var firmaDatax = $("#signature").jSignature("getData");
    console.log(firmaDatax);

    var flg_firma = $('#FLG_EDITAR').val();
    console.log(flg_firma);

    if ($("#FECHA_PLAN_ACCION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_PLAN_ACCION").parents("span").addClass("valError");
        objData.push({ "FECHA_PLAN_ACCION": [{ ErrorMessage: "Debe ingresar una fecha válida" }] })
    }
    if ($("#DESCRIPCION").val() == "") {
        flg = false;
        $("#DESCRIPCION").parents("span").addClass("valError");
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar una descripción" }] })
    }
    if ($("#NORMA_AFECTADA").val() == "") {
        flg = false;
        $("#NORMA_AFECTADA").parents("span").addClass("valError");
        objData.push({ "NORMA_AFECTADA": [{ ErrorMessage: "Debe ingresar una norma afectada" }] })
    }
    if (flg_firma == "0") {
        if (!firmaData || firmaData.length === 0 || !firmaData[0].x || firmaData[0].x.length === 0 || !firmaData[0].y || firmaData[0].y.length === 0) {
            flg = false;
            $("#signature").parents("span").addClass("valError");
            objData.push({ "signature": [{ ErrorMessage: "Debe ingresar una firma" }] });
            console.log("El área de firma está vacía.");
        }
    } else {
        if (!firmaDatax || firmaDatax === "data:image/png;base64,") {
            flg = false;
            $("#signature").parents("span").addClass("valError");
            objData.push({ "signature": [{ ErrorMessage: "Debe ingresar una firma" }] });
            console.log("El área de firma está vacía..");
        }
    }
    
    if ($("#PERSONA").val() == "") {
        flg = false;
        $("#PERSONA").parents("span").addClass("valError");
        objData.push({ "PERSONA": [{ ErrorMessage: "Debe ingresar el nombre del firmante" }] })
    }

    if (flg) {
        $("#divErrorCabecera").hide();
    }
    else {
        $("#divErrorCabecera").html('<strong>No se puede grabar</strong><ul id="ulListaErrorCabecera"></ul>');
        errorAddJS("divErrorCabecera", "ulListaErrorCabecera", objData)
    }

    return flg;
}

function validarCamposVacios() {
    $(".valError").removeClass("valError");
    var objDataMensaje = [];
    var flg = true;

    if ($("#tblData tr.recorrerfila").length === 0) {
        bootbox.alert("Debe haber al menos una fila en la tabla");
    } else {
        $("#tblData tr.recorrerfila").each(function (index, fila) {
            var ident = $(fila).attr("identificador");

            var Item = $(fila).find("td").eq(1).html();

            if ($(fila).find("#txtMedidas_" + ident).val() == "") {
                flg = false;
                objDataMensaje.push({ "txtMedidas_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar una descripción" }] })
                errorObject("txtMedidas_" + ident);
            }
            if ($(fila).find("#txtAnalisis_" + ident).val() == "") {
                flg = false;
                objDataMensaje.push({ "txtAnalisis_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar un análisis" }] })
                errorObject("txtAnalisis_" + ident);
            }
            if ($(fila).find("#txtFechaI_" + ident).data("kendoDatePicker").value() == null) {
                flg = false;
                objDataMensaje.push({ "txtFechaI_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar una fecha inicio válida" }] })
                $(fila).find("#txtFechaI_" + ident).parents("span").addClass("valError");
            }
            if ($(fila).find("#txtFechaF_" + ident).data("kendoDatePicker").value() == null) {
                flg = false;
                objDataMensaje.push({ "txtFechaF_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar una fecha termino válida" }] })
                $(fila).find("#txtFechaF_" + ident).parents("span").addClass("valError");
            }
            if ($(fila).find("#txtResponsable_" + ident).val() == "") {
                flg = false;
                objDataMensaje.push({ "txtResponsable_": [{ ErrorMessage: "En el Item " + Item + ": Debe ingresar un responsable" }] })
                errorObject("txtResponsable_" + ident);
            }

        });


    }
    if (flg) {
        $("#divErrorDetalle").hide();
    }
    else {
        $("#divErrorDetalle").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDetalle"></ul>');
        errorAddJS("divErrorDetalle", "ulListaErrorDetalle", objDataMensaje)
    }

    return flg;

}


function obtenerSumaFlg() {
    var grid = $("#gridPlanAccion").data("kendoGrid");
    var data = grid.dataSource.data();
    var sumaFLG_ACTIVO = 0;

    for (var i = 0; i < data.length; i++) {
        sumaFLG_ACTIVO += parseInt(data[i].FLG_ACTIVO);
    }

    return sumaFLG_ACTIVO;
}

function verificarSituacionFO() {
    var grid = $("#gridBandeja").data("kendoGrid");
    var data = grid.dataSource.data();

    for (var i = 0; i < data.length; i++) {
        //console.log(data[i]);
        if (data[i].ID_SITUACION_FO == "3") {
            return true;
        }
    }

    return false;
}

function tramiteFinalizadoFO() {
    var grid = $("#gridBandeja").data("kendoGrid");
    var data = grid.dataSource.data();

    for (var i = 0; i < data.length; i++) {
        console.log(data[i]);
        if (data[i].ID_SITUACION_FO == "4") {
            return true;
        }
    }

    return false;
}

function verificarPlanAccion() {
    var grid = $("#gridBandeja").data("kendoGrid");
    var data = grid.dataSource.data();

    if (data.length > 0) {
        var primeraFila = data[0];

        if (!primeraFila.XFECHA_ENVIO_F || !primeraFila.RESPUESTA) {
            return true;
        }
    }

    return false;
}


$(document).on("change", ".clsfechaI", function () {

    var identificador = $(this).closest('tr').attr('identificador');

    var fechaInicial = $("#txtFechaI_" + identificador).data("kendoDatePicker").value();

    var fechaFinal = $("#txtFechaF_" + identificador).data("kendoDatePicker");
    fechaFinal.value(null);
    fechaFinal.min(fechaInicial);
    //fechaFinal.max(new Date());

});