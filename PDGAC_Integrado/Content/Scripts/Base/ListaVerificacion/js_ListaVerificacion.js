$(function () {
    
    $("#FECHA_REVISION").css("width", "100%").kendoDatePicker();
    $("#REVISION").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    
    $("#ID_TIPO_INSPECCIONES").kendoMultiSelect({        
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            if ($("#ID_TIPO_INSPECCIONES").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#ID_TIPO_INSPECCIONES").data("kendoMultiSelect").value()) != "" && $("#ID_TIPO_INSPECCIONES").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/ListaVerificacionDSA/GetGiroCT',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Index: $("#ID_TIPO_INSPECCIONES").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            var T_GENM_COORDINACION_TECNICAS = data.o_Tipo_Inspeccion.T_GENM_COORDINACION_TECNICAS;
                            var T_GENM_GIROS = data.o_Tipo_Inspeccion.T_GENM_GIROS;

                            var lObjetoCT = [];
                            var multiselectCT = $("#ID_COORDINACION_TECNICA").data("kendoComboBox");
                            multiselectCT.setDataSource(lObjetoCT);
                            multiselectCT.value([]);

                            var lObjetoGiro = [];
                            var multiselectGiro = $("#ID_GIROS").data("kendoMultiSelect");
                            multiselectGiro.setDataSource(lObjetoGiro);
                            multiselectGiro.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#ID_HABILITACIONES").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoLista = [];
                            var multiselectLista = $("#ID_LISTA_ASOCIADA").data("kendoMultiSelect");
                            multiselectLista.setDataSource(lObjetoLista);
                            multiselectLista.value([]);


                            //var lObjeto = [];
                            lObjetoCT.push({
                                value: "",
                                text: ""
                            });
                            $.each(T_GENM_COORDINACION_TECNICAS, function (index, value) {
                                var Objeto = {
                                    value: value.ID_COORDINACION_TECNICA,
                                    text: value.DESCRIPCION
                                }
                                lObjetoCT.push(Objeto);
                            });
                            var multiselect = $("#ID_COORDINACION_TECNICA").data("kendoComboBox");
                            multiselect.setDataSource(lObjetoCT);
                            multiselect.value([]);


                            $.each(T_GENM_GIROS, function (index, value) {
                                var Objeto = {
                                    value: value.ID_GIRO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoGiro.push(Objeto);
                            });
                            var multiselect = $("#ID_GIROS").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoGiro);
                            multiselect.value([]);


                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });

            }
            else {
                var lObjetoCT = [];
                var multiselectCT = $("#ID_COORDINACION_TECNICA").data("kendoComboBox");
                multiselectCT.setDataSource(lObjetoCT);
                multiselectCT.value([]);

                var lObjetoGiro = [];
                var multiselectGiro = $("#ID_GIROS").data("kendoMultiSelect");
                multiselectGiro.setDataSource(lObjetoGiro);
                multiselectGiro.value([]);

                var lObjetoHab = [];
                var multiselectHab = $("#ID_HABILITACIONES").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoLista = [];
                var multiselectLista = $("#ID_LISTA_ASOCIADA").data("kendoMultiSelect");
                multiselectLista.setDataSource(lObjetoLista);
                multiselectLista.value([]);
            }


        }
    });

    $("#ID_COORDINACION_TECNICA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#ID_COORDINACION_TECNICA").data("kendoComboBox").value()) != "" && $("#ID_COORDINACION_TECNICA").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/ListaVerificacionDSA/GetListaAsociada',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_CT: $.trim($("#ID_COORDINACION_TECNICA").data("kendoComboBox").value())                            
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                
                                var T_GENM_LISTA_VERIFICACION_DSA = data.o_ListaVerificacion;

                                var lObjetoLista = [];
                                var multiselectLista = $("#ID_LISTA_ASOCIADA").data("kendoMultiSelect");
                                multiselectLista.setDataSource(lObjetoLista);
                                multiselectLista.value([]);


                                $.each(T_GENM_LISTA_VERIFICACION_DSA, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_LISTA_ANTERIOR,
                                        text: value.DESCRIPCION_LISTA_ANTERIOR
                                    }
                                    lObjetoLista.push(Objeto);
                                });
                                var multiselect = $("#ID_LISTA_ASOCIADA").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoLista);
                                multiselect.value([]);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjetoLista = [];
                    var multiselectLista = $("#ID_LISTA_ASOCIADA").data("kendoMultiSelect");
                    multiselectLista.setDataSource(lObjetoLista);
                    multiselectLista.value([]);
                }
            }
            
        }
    });

    $("#ID_GIROS").kendoMultiSelect({        
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            if ($("#ID_GIROS").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#ID_GIROS").data("kendoMultiSelect").value()) != "" && $("#ID_GIROS").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/ListaVerificacionDSA/GetHabilitacion',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_CT: $.trim($("#ID_COORDINACION_TECNICA").data("kendoComboBox").value()),
                        Id_Giro: $.trim($("#ID_GIROS").data("kendoMultiSelect").value())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            
                            var T_GENM_HABILITACION = data.o_Habilitacion;
                            
                            var lObjetoHab = [];
                            var multiselectHab = $("#ID_HABILITACIONES").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            
                            lObjetoHab.push({
                                value: 0,
                                text: "SIN HABILITACION"
                            });
                            
                            $.each(T_GENM_HABILITACION, function (index, value) {
                                var Objeto = {
                                    value: value.ID_HABILITACION,
                                    text: value.DESCRIPCION
                                }
                                lObjetoHab.push(Objeto);
                            });
                            var multiselect = $("#ID_HABILITACIONES").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoHab);
                            multiselect.value([]);


                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });

            }
            else {
                var lObjetoHab = [];
                var multiselectHab = $("#ID_HABILITACIONES").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

            }

        }
    });

    $("#ID_HABILITACIONES").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"/*,
        change: function (e) {
            if ($("#ID_HABILITACIONES").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
                
            } 

        }*/
    });

    $("#ID_DATO_LISTAS_DSA").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#ID_DATO_LISTAS_DSA").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

        }
    });

    $("#ID_LISTA_ASOCIADA").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#ID_LISTA_ASOCIADA").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

        }
    });

    $("#ID_TIPO_ACTIVIDADES").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#ID_TIPO_ACTIVIDADES").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

        }
    });

    $("#btnRegistrarLista").click(function () {
        saveListaVerificacion();
    });

    $("#btnRegRevision").click(function () {
        saveRevisionDSA();
    });
    
    //$("#FLG_REVISION").bootstrapToggle({
    //    on: 'CARGAR CONTENIDO ANTERIOR',
    //    off: 'LISTA NUEVA'
    //});
});

function saveListaVerificacion() {

    if (validListaVerificacion()) {
                
        var T_GENM_LISTA_VERIFICACION_DSA = {
            XID_LISTA_VERIFICACION_DSA: $("#XID_LISTA_VERIFICACION_DSA").val().trim(),
            DESCRIPCION_LISTA: $("#DESCRIPCION_LISTA").val().trim(),
            NOMBRE_LISTA: $("#NOMBRE_LISTA").val().trim(),
            ID_TIPO_INSPECCIONES: $("#ID_TIPO_INSPECCIONES").data("kendoMultiSelect").value(),
            ID_COORDINACION_TECNICA: $("#ID_COORDINACION_TECNICA").data("kendoComboBox").value(),
            ID_GIROS: $("#ID_GIROS").data("kendoMultiSelect").value(),
            ID_HABILITACIONES: $("#ID_HABILITACIONES").data("kendoMultiSelect").value(),
            ID_LISTA_ASOCIADA: $("#ID_LISTA_ASOCIADA").data("kendoMultiSelect").value(),
            ID_DATO_LISTAS_DSA: $("#ID_DATO_LISTAS_DSA").data("kendoMultiSelect").value(),
            ID_TIPO_ACTIVIDADES: $("#ID_TIPO_ACTIVIDADES").data("kendoMultiSelect").value(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            FLG_LUGAR: $('input[name=FLG_LUGAR]:checked').val(),
            REVISION: $("#REVISION").val(),
            FECHA_REVISION: $("#FECHA_REVISION").val()
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ListaVerificacionDSA/SaveListaVerificacion',
            type: 'POST',
            data: JSON.stringify({ objListaVerificacion: T_GENM_LISTA_VERIFICACION_DSA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridListaVerificacion();

                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
            

    }

}

function validListaVerificacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#DESCRIPCION_LISTA").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION_LISTA": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }

    if ($("#NOMBRE_LISTA").val().trim() == "") {
        flg = false;
        objData.push({ "NOMBRE_LISTA": [{ ErrorMessage: "Debe ingresar el nombre de la lista" }] })
    }

    if ($("#REVISION").val().trim() == "") {
        flg = false;
        objData.push({ "REVISION": [{ ErrorMessage: "Debe ingresar el número de la revisión" }] })
    }

    if ($("#FECHA_REVISION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_REVISION").parents("span").addClass("valError");
        objData.push({ "txtFechaIni": [{ ErrorMessage: "Debe ingresar una fecha de revisión" }] })
    }

    if ($("#ID_TIPO_INSPECCIONES").data("kendoMultiSelect").value() == null || $("#ID_TIPO_INSPECCIONES").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_INSPECCIONES_taglist ID_TIPO_INSPECCIONES_listbox"]').parent("div").addClass("valError");
        objData.push({ "ID_TIPO_INSPECCIONES": [{ ErrorMessage: "Debe seleccionar un tipo de inspeccion" }] })        
    }

    if ($("#ID_TIPO_ACTIVIDADES").data("kendoMultiSelect").value() == null || $("#ID_TIPO_ACTIVIDADES").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_ACTIVIDADES_taglist ID_TIPO_ACTIVIDADES_listbox"]').parent("div").addClass("valError");
        objData.push({ "ID_TIPO_ACTIVIDADES": [{ ErrorMessage: "Debe seleccionar un tipo de actividad" }] })
    }

    if ($("#ID_COORDINACION_TECNICA").data("kendoComboBox").value() == null || $("#ID_COORDINACION_TECNICA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_COORDINACION_TECNICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_COORDINACION_TECNICA": [{ ErrorMessage: "Debe seleccionar la coordinacion tecnica" }] })
    }

    if ($("#ID_GIROS").data("kendoMultiSelect").value() == null || $("#ID_GIROS").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="ID_GIROS_taglist ID_GIROS_listbox"]').parent("div").addClass("valError");
        objData.push({ "ID_GIROS": [{ ErrorMessage: "Debe seleccionar un giro como mínimo" }] })
    }

    if ($("#ID_HABILITACIONES").data("kendoMultiSelect").value() == null || $("#ID_HABILITACIONES").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="ID_HABILITACIONES_taglist ID_HABILITACIONES_listbox"]').parent("div").addClass("valError");
        objData.push({ "ID_HABILITACIONES": [{ ErrorMessage: "Debe seleccionar una habilitacion como mínimo" }] })
    }
        

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function saveRevisionDSA() {

    if (validListaVerificacion()) {

        var T_GENM_LISTA_VERIFICACION_DSA = {
            XID_LISTA_VERIFICACION_DSA: $("#XID_LISTA_VERIFICACION_DSA").val().trim(),
            DESCRIPCION_LISTA: $("#DESCRIPCION_LISTA").val().trim(),
            NOMBRE_LISTA: $("#NOMBRE_LISTA").val().trim(),
            ID_TIPO_INSPECCIONES: $("#ID_TIPO_INSPECCIONES").data("kendoMultiSelect").value(),
            ID_COORDINACION_TECNICA: $("#ID_COORDINACION_TECNICA").data("kendoComboBox").value(),
            ID_GIROS: $("#ID_GIROS").data("kendoMultiSelect").value(),
            ID_HABILITACIONES: $("#ID_HABILITACIONES").data("kendoMultiSelect").value(),
            ID_LISTA_ASOCIADA: $("#ID_LISTA_ASOCIADA").data("kendoMultiSelect").value(),
            ID_DATO_LISTAS_DSA: $("#ID_DATO_LISTAS_DSA").data("kendoMultiSelect").value(),
            ID_TIPO_ACTIVIDADES: $("#ID_TIPO_ACTIVIDADES").data("kendoMultiSelect").value(),
            FLG_ESTADO: $('input[name=FLG_ESTADO]:checked').val(),
            FLG_LUGAR: $('input[name=FLG_LUGAR]:checked').val(),
            REVISION: $("#REVISION").val(),
            FECHA_REVISION: $("#FECHA_REVISION").val(),
            FLG_REVISION: $("input[name=FLG_REVISION]:checked").val()
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ListaVerificacionDSA/SaveRevisionDSA',
            type: 'POST',
            data: JSON.stringify({ objListaVerificacion: T_GENM_LISTA_VERIFICACION_DSA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridListaVerificacion();

                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });


    }

}