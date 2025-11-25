$(document).ready(function () {
    getLocation();
    var inspecion_lista = $("#XID_INSPECCION_MEDICO").val();

    $("#signature").jSignature({ width: 250, height: 200, color: "#000000", lineWidth: 3, "background-color": "#BDBDBD" });
    $("#signatureInsp").jSignature({ width: 250, height: 200, color: "#000000", lineWidth: 3, "background-color": "#BDBDBD" });

    if (inspecion_lista == "") {
        $(".btnadjuntararchivo").toggleDisable();
    }


    $('[data-toggle="tooltip"]').tooltip();

    $('.fileevidencia').fileinput({
        language: 'es',
        //showUpload: true,
        maxFileSize: 5242880,
        maxFileCount: 3,
        showPreview: false,
        browseLabel: '',
        removeLabel: '',
        //layoutTemplates: { actions: '<div class="file-actions">\n' + ' <div class="file-footer-buttons">\n' + '{delete}' + ' </div>\n' + ' {drag}\n' + ' <div class="clearfix"></div>\n' + '</div>', actionDelete: '<button type="button" class="kv-file-remove btn btn-xs btn-default" title="Eliminar archivo"><i class="glyphicon glyphicon-trash text-danger"></i></button>\n' },
        //uploadUrl: "/InspeccionListaDSA/FileDiscrepancia",
        allowedFileExtensions: ['pdf', 'docx', 'doc', 'jpg', 'png']
    });

    $("#NUMERO_OI").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });


    if ($('input[id=o_T_GEND_FIRMA_INSP_MEDICO_FLG_FIRMO_INSPECCION]:checked').val() == "true") {
        $(".divDatosInspeccion").addClass("col-lg-6").removeClass("col-lg-12");
        $(".divFirmaInspeccion").removeClass("hidden");
    }

    var tipo_lugar = $("#ID_TIPO_LUGAR_DS").val();
    //console.log(tipo_lugar);

    if (tipo_lugar == 883) {
        //aerodromo
        $("#optAerodromoOrdenInspeccion").show();
        $("#optHelipuertoOrdenInspeccion").hide();
        $("#optPaisCiudad").hide();
        $("#optUbigeoNacionalOrdenInspeccion").hide();
        $("#optUbigeoNacionalOrdenInspeccion2").hide();
    }
    else if (tipo_lugar == 902) {
        //ubigeo
        $("#optAerodromoOrdenInspeccion").hide();
        $("#optHelipuertoOrdenInspeccion").hide();
        $("#optPaisCiudad").hide();
        $("#optUbigeoNacionalOrdenInspeccion").show();
        $("#optUbigeoNacionalOrdenInspeccion2").show();
    }
    else if (tipo_lugar == 901) {
        //helipuerto
        $("#optAerodromoOrdenInspeccion").hide();
        $("#optHelipuertoOrdenInspeccion").show();
        $("#optPaisCiudad").hide();
        $("#optUbigeoNacionalOrdenInspeccion").hide();
        $("#optUbigeoNacionalOrdenInspeccion2").hide();
    }
    else if (tipo_lugar == 941) {
        //lugar extranjero
        $("#optAerodromoOrdenInspeccion").hide();
        $("#optHelipuertoOrdenInspeccion").hide();
        $("#optPaisCiudad").show();
        $("#optUbigeoNacionalOrdenInspeccion").hide();
        $("#optUbigeoNacionalOrdenInspeccion2").hide();
    }


    var aaaa = $("#o_T_GENM_PROGRAMACION_MEDICO_DESC_ANO").val();
    var mm = $("#o_T_GENM_PROGRAMACION_MEDICO_ID_MES").val();

    $('a[data-toggle="tab"]').on('click', function () {
        if ($(this).parent('li').hasClass('disabled')) {
            return false;
        };
    });

    $(".tabNext").click(function () {

        var valid = $(this).attr("valida-dato");
        var flgNext = true;

        switch (valid) {
            case 'general':
                if (validGeneral()) {
                    if (validRepresentante()) {
                        if (validaContenido()) {
                            if (validAuditado()) {
                                saveGeneral();
                            }
                        }
                    }
                }
                break;
            case 'discrepancia':
                if (validaGenOficio()) {
                    saveNextDiscrepancia();
                }
                break;
            case 'oficio':
                /*if (validCorrectiva()) {
                    saveCorrectiva();
                }*/
                break;
        }

    });

    $(".tabBack").click(function () {
        var back = $(this).attr("back-tab");
        switch (back) {
            case 'general':
                $("#tab1").removeClass('disabled').addClass('active');
                $("#tab2").removeClass('active').addClass('disabled');
                $("#rpt1").addClass('active');
                $("#rpt2").removeClass('active');
                break;
            case 'discrepancia':
                $("#tab2").removeClass('disabled').addClass('active');
                $("#tab3").removeClass('active').addClass('disabled');
                $("#rpt2").addClass('active');
                $("#rpt3").removeClass('active');
                loadDiscrepancia();
                break;
            case 'oficio':
                $("#tab3").removeClass('disabled').addClass('active');
                $("#tab4").removeClass('active').addClass('disabled');
                $("#rpt3").addClass('active');
                $("#rpt4").removeClass('active');
                break;
        }

    });

    $(".tabSiguiente").click(function () {

        $("#tab1").removeClass('active').addClass('disabled');
        $("#tab2").removeClass('disabled').addClass('active');
        $("#rpt1").removeClass('active');
        $("#rpt2").addClass('active');

    });

    //enviar correo
    $("#btnSenMessage").click(function () {

        if (validGeneral()) {
            if (validRepresentante()) {
                if (validaContenido()) {
                    if (validAuditado()) {
                        saveEnvioCorreo();
                    }
                }
            }
        }

    });

    //enviar correo again
    $("#btnSenMessageAgain").click(function () {

        if (validAuditado()) {
            saveSendCorreo();
        }

    });

    //clase combo
    $(".cmbListaInspeccion").change(function () {

        var identi = $(this).attr("identificador");

        var cmbInspeccion = $("#cmbListaResutado_" + identi + " option:selected").val();

        if (cmbInspeccion != "" && cmbInspeccion != null) {
            if (validGeneral()) {
                if (validMatricula()) {
                    if (validPersonalAeronautico()) {
                        if (validRepresentante()) {
                            //if (validComboDescrip(identi)) {
                            saveComboGeneral();
                            //}
                        } else {
                            $("#cmbListaResutado_" + identi).val('');
                        }
                    } else {
                        $("#cmbListaResutado_" + identi).val('');
                    }
                } else {
                    $("#cmbListaResutado_" + identi).val('');
                }
            } else {
                $("#cmbListaResutado_" + identi).val('');
            }
        }

        var flag = 0;

        $("#tblContenido tr.recorrerfila").each(function (index, element) {

            var ident = $(this).attr("identificador");
            if ($(element).find("#cmbListaResutado_" + ident + "  option:selected").val() == "2") {
                flag = 1;

            }

        });

        if (flag == 1) {
            $('#FLG_SATISFACTORIA').bootstrapToggle('on');
        } else {
            $('#FLG_SATISFACTORIA').bootstrapToggle('off');
        }


    });

    $("#btnUpdateInspeccionado").click(function () {

        $("#o_T_GEND_FIRMA_INSP_MEDICO_XID_TIPO_DOCUMENTO").val('');
        $("#o_T_GEND_FIRMA_INSP_MEDICO_NOMBRE_INSP").val('');
        $("#o_T_GEND_FIRMA_INSP_MEDICO_APELLIDO_PATERNO_INSP").val('');
        $("#o_T_GEND_FIRMA_INSP_MEDICO_APELLIDO_MATERNO_INSP").val('');
        $("#o_T_GEND_FIRMA_INSP_MEDICO_DESC_TIPO_DOCUMENTO").val('');
        $("#o_T_GEND_FIRMA_INSP_MEDICO_DESC_CARGO").val('');
        $("#o_T_GEND_FIRMA_INSP_MEDICO_NUMERO_DOCUMENTO").val('');
        $("#o_T_GEND_FIRMA_INSP_MEDICO_NUMERO_TELEFONO").val('');
        //$("#o_T_GEND_FIRMA_INSP_MEDICO_CORREO").val('');
        $("#o_T_GEND_FIRMA_INSP_MEDICO_OBSERVACION_INSP").val('');
        $("#btnUpdateFirmaInsp").click();

        var dataInspeccionado = $('#gridRepresentante').data("kendoGrid").dataSource.data();

        //Representante
        var lObjInspeccionado = [];
        var multiselect = $("#cmbInspeccionado").data("kendoComboBox");
        multiselect.setDataSource(lObjInspeccionado);
        multiselect.value([]);

        lObjInspeccionado.push({
            value: "",
            text: "[Seleccione]"
        });
        $.each(dataInspeccionado, function (index, item) {
            var Inspeccionado = {
                value: item.NUMERO_DOCUMENTO,
                text: item.NOMBRES_RESP + ' ' + item.APELLIDO_PATERNO_RESP + ' ' + item.APELLIDO_MATERNO_RESP
            }
            lObjInspeccionado.push(Inspeccionado);
        });

        //Correo      
        var lObjetoCorreo = [];
        var multiselectCorreo = $("#l_Correo_Idx").data("kendoMultiSelect");
        multiselectCorreo.setDataSource(lObjetoCorreo);
        multiselectCorreo.value([]);

        $.each(dataInspeccionado, function (index, item) {
            var Correos = {
                value: item.CORREO,
                text: item.CORREO
            }
            lObjetoCorreo.push(Correos);
        });

    });

    //Deshabilitar botones
    $("#btnAddPersonal").toggleDisable();
    $("#btnAddRepresentante").toggleDisable();

    //Representante
    $("#btnSearchRepresentante").click(function () {
        _GetInfoRepresentante();
    });

    $("#btnAddRepresentante").click(function () {
        AddRepresentante();
    });

    //key up
    $('#NUMERO_DOCUMENTO').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoRepresentante();
        }
    });

    //reloj
    $('#datetimepickerHoraInicio').clockpicker();
    $('#datetimepickerHoraSalida').clockpicker();
    $('#datetimepickerHoraLlegada').clockpicker();

    
    loadRepresentante();



    $("#FECHA_INSPECCION").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa, parseInt(mm) - 1, 1),
        max: new Date(aaaa, mm, 0),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
            }

            if (value < dt.min()) {
                dt.value(dt.min());
            } else if (value > dt.max()) {
                dt.value(dt.max());
            }
        }
    });
    
    $("#ID_TIPO_LUGAR_DS").kendoComboBox({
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
                var selected = cmb.value();
                $(".optOrdenInspeccion").css("display", "none");

                switch (selected) {
                    case "883":
                        $("#optAerodromoOrdenInspeccion").css("display", "block");
                        break;
                    case "901":
                        $("#optHelipuertoOrdenInspeccion").css("display", "block");
                        break;
                    case "902":
                        $("#optUbigeoNacionalOrdenInspeccion").css("display", "block");
                        $("#optUbigeoNacionalOrdenInspeccion2").css("display", "block");
                        break;
                    case "941":
                        $("#optPaisCiudad").css("display", "block");
                        break;
                }

            }
        }
    });

    $("#ID_AERODROMO_INICIO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#ID_HELIPUERTO_INICIO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });


    $("#XDEPARTAMENTO").kendoComboBox({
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
                if ($.trim($("#XDEPARTAMENTO").data("kendoComboBox").value()) != "" && $("#XDEPARTAMENTO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/InspeccionListaDSA/ComboProvincia",
                        data: {
                            XDEPARTAMENTO: $("#XDEPARTAMENTO").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorLista", "ulListaError", data.errores);
                            } else {
                                var T_GENM_PROVINCIA = data.T_GENM_PROVINCIA;

                                var lObjetoProvincia = [];
                                var multiselectProv = $("#XPROVINCIA").data("kendoComboBox");
                                multiselectProv.setDataSource(lObjetoProvincia);
                                multiselectProv.value([]);

                                var lObjetoDistrito = [];
                                var multiselectDis = $("#XDISTRITO").data("kendoComboBox");
                                multiselectDis.setDataSource(lObjetoDistrito);
                                multiselectDis.value([]);

                                lObjetoProvincia.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });

                                $.each(T_GENM_PROVINCIA, function (index, value) {
                                    var Objeto = {
                                        value: value.XPROVINCIA,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoProvincia.push(Objeto);
                                });
                                var multiselect = $("#XPROVINCIA").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoProvincia);
                                multiselect.value([]);
                            }

                            desbloqObject();
                        }
                    });
                }
            }
        }
    });

    $("#XPROVINCIA").kendoComboBox({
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

                if ($.trim($("#XPROVINCIA").data("kendoComboBox").value()) != "" && $("#XPROVINCIA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/InspeccionListaDSA/ComboDistrito",
                        data: {
                            XPROVINCIA: $("#XPROVINCIA").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorLista", "ulListaError", data.errores);
                            } else {
                                var T_GENM_DISTRITO = data.T_GENM_DISTRITO;

                                var lObjetoDistrito = [];
                                var multiselectDis = $("#XDISTRITO").data("kendoComboBox");
                                multiselectDis.setDataSource(lObjetoDistrito);
                                multiselectDis.value([]);

                                lObjetoDistrito.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });

                                $.each(T_GENM_DISTRITO, function (index, value) {
                                    var Objeto = {
                                        value: value.XDISTRITO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoDistrito.push(Objeto);
                                });
                                var multiselect = $("#XDISTRITO").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoDistrito);
                                multiselect.value([]);
                            }

                            desbloqObject();
                        }
                    });
                }

            }
        }
    });

    $("#XDISTRITO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });
    
    $("#XID_TIPO_DOCUMENTO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

            LimpiarRepresentante();
            $("#NUMERO_DOCUMENTO").val('');
            $("#NOMBRES_RESP").toggleDisable();
            $("#APELLIDO_PATERNO_RESP").toggleDisable();
            $("#APELLIDO_MATERNO_RESP").toggleDisable();
            $("#btnAddRepresentante").toggleDisable();
        }
    });



    $("#cmbInspeccionado").kendoComboBox({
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
                if ($.trim($("#cmbInspeccionado").data("kendoComboBox").value()) != "" && $("#cmbInspeccionado").data("kendoComboBox").value() != null) {
                    var dataInspeccionado = $('#gridRepresentante').data("kendoGrid").dataSource.data();

                    $.each(dataInspeccionado, function (index, item) {
                        if ($("#cmbInspeccionado").data("kendoComboBox").value() == item.NUMERO_DOCUMENTO) {
                            $("#o_T_GEND_FIRMA_INSP_MEDICO_XID_TIPO_DOCUMENTO").val(item.XID_TIPO_DOCUMENTO);
                            $("#o_T_GEND_FIRMA_INSP_MEDICO_NOMBRE_INSP").val(item.NOMBRES_RESP);
                            $("#o_T_GEND_FIRMA_INSP_MEDICO_APELLIDO_PATERNO_INSP").val(item.APELLIDO_PATERNO_RESP);
                            $("#o_T_GEND_FIRMA_INSP_MEDICO_APELLIDO_MATERNO_INSP").val(item.APELLIDO_MATERNO_RESP);
                            $("#o_T_GEND_FIRMA_INSP_MEDICO_DESC_TIPO_DOCUMENTO").val(item.DESC_TIPO_DOCUMENTO);
                            $("#o_T_GEND_FIRMA_INSP_MEDICO_DESC_CARGO").val(item.DESC_CARGO);
                            $("#o_T_GEND_FIRMA_INSP_MEDICO_NUMERO_DOCUMENTO").val(item.NUMERO_DOCUMENTO);
                            $("#o_T_GEND_FIRMA_INSP_MEDICO_NUMERO_TELEFONO").val(item.NUMERO_TELEFONO);
                            //$("#o_T_GEND_FIRMA_INSP_MEDICO_CORREO").val(item.CORREO);
                        }
                    });

                }
            }
        }
    });

    $("#l_Correo_Idx").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });

    $(".checkboxFirma").click(function () {

        var chkFirma = $("#o_T_GEND_FIRMA_INSP_MEDICO_FLG_FIRMO_INSPECCION").is(':checked');
        if (chkFirma) {
            $(".divDatosInspeccion").addClass("col-lg-6").removeClass("col-lg-12");
            $(".divFirmaInspeccion").removeClass("hidden");
        }
        else {
            $(".divDatosInspeccion").addClass("col-lg-12").removeClass("col-lg-6");
            $(".divFirmaInspeccion").addClass("hidden");
        }

    });

    /*discrepancias*/



    $("#btnRegistrarInspeccion").bind("click", function () {
        saveEvaluacion();
    });

    $("#btnAddDiscrepancia").bind("click", function () {
        saveDiscrepancia();
    });

    $("#btnLevantar").bind("click", function () {
        openLevantamiento();
    });

    $("#btnExtension").bind("click", function () {
        openExtension();
    });

    $("#btnSubirDiscrepancia").click(function () {
        subirArchivo();
    });


    $("#gridPersonalAeronautico").on("click", ".k-grid-EliminarPersonal", function (e) {
        e.preventDefault();
        var grid = $("#gridPersonalAeronautico").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //var itemData = grid.dataItem(grid.select());

        bootbox.confirm("¿Está seguro de eliminar al personal aeronautico " + dataItem.NOMBRES_TRIP + " " + dataItem.APELLIDO_PATERNO_TRIP + " " + dataItem.APELLIDO_MATERNO_TRIP + " ?", function (res) {
            if (res) {
                grid.dataSource.remove(dataItem);

            }
        });

    });

    $("#gridRepresentante").on("click", ".k-grid-EliminarRepresentante", function (e) {
        e.preventDefault();
        var grid = $("#gridRepresentante").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //var itemData = grid.dataItem(grid.select());

        bootbox.confirm("¿Está seguro de eliminar al representante " + dataItem.NOMBRES_RESP + " " + dataItem.APELLIDO_PATERNO_RESP + " " + dataItem.APELLIDO_MATERNO_RESP + " ?", function (res) {
            if (res) {
                grid.dataSource.remove(dataItem);

            }
        });

    });


    $('#FLG_SATISFACTORIA').bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });



    $(".btncomeback").bind("click", function () {
        comeBack();
    });

    $("#tblContenido tr.recorrerfila button.btnSubirArchivo").on("click", function () {

        var ident = $(this).attr("identificador");
        console.log(ident);
        var formData = new FormData();

        var totalFiles = document.getElementById("file_evidencia_" + ident).files.length;
        console.log(totalFiles);

        for (var i = 0; i < totalFiles; i++) {
            var file = document.getElementById("file_evidencia_" + ident).files[i];
            console.log(file);
            formData.append("Documento_Adjunto", file);
        }
        //formData.append("XID_DISCREPANCIA", ident);
        console.log(formData);

    });

    $("#tblContenido tr.recorrerfila button.btnadjuntararchivo").click(function (e) {
        var ident = $(this).attr("identificador");

        var url = '/InspeccionListaDSA/ArchivosListaDSA?In_Contenido=' + ident + "&In_Inspeccion=" + $("#XID_INSPECCION_MEDICO").val();

        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";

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
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });

    });



    $("#btnSaveDiscrepancia").click(function () {
        if (validaSaveDiscrepancia()) {

            var nFilas = $("#tblListaVerificacion tr.recorrerLista").length;
            console.log(nFilas);

            var formData = new FormData();
            var objConforAjax = [];

            $("#tblListaVerificacion tr.recorrerLista").each(function (index, element) {


                var ident = $(this).attr("identificador");




                var totalFiles = document.getElementById("file_evidencia_" + ident).files.length;
                console.log(totalFiles);


                for (var i = 0; i < totalFiles; i++) {
                    var file = document.getElementById("file_evidencia_" + ident).files[i];
                    console.log(file);
                    var names = file.name + '^' + ident;
                    console.log(names);
                    formData.append("Documento_Adjunto", file, names);
                }

                var dataConfor = {
                    XINSPECCION: $("#XID_INSPECCION").val(),
                    XACTIVIDAD_DS: $("#XID_PROGRAMACION_MEDICO").val(),
                    XPERSONA_JURIDICA: $("#o_T_GENM_PROGRAMACION_MEDICO_XID_PERSONA_JURIDICA").val(),
                    XFECHA_VENCIMIENTO: $("#FECHA_VENCIMIENTO_" + ident).val(),
                    XTIPO_SUSTENTO: $("#XID_TIPO_SUSTENTO_" + ident).val(),
                    DOCUMENTO_SUSTENTO: $("#DEC_RAP_" + ident).val(),
                    XDISCREP_CRI_COORDI_DS: $("#XDISCREP_CRITICIDAD_DS_" + ident + "  option:selected").val(),
                    OBSERVACION_DISC: $("#OBSERVACION_" + ident).val(),
                    XTIPO_ACTIVIDAD_DS: $("#o_T_GENM_PROGRAMACION_MEDICO_XID_TIPO_ACTIVIDAD_DS").val(),
                    ORDEN: ident,
                    XID_INSPECCION_MEDICO: $("#XID_INSPECCION_MEDICO").val(),
                    ID_CONTENIDO_LISTA_DSA: $("#ID_CONTENIDO_LISTA_" + ident).val()
                }

                objConforAjax.push(dataConfor);

            });

            console.log(objConforAjax);
            var l_Discrepancia = JSON.stringify(objConforAjax)

            formData.append("l_Discrepancia", l_Discrepancia);


            $.ajax({
                datatype: 'json',
                url: '/InspeccionListaDSA/FileDiscrepancia',
                type: 'POST',
                contentType: false,
                processData: false,
                data: formData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.rpta) {
                        errorAddModelo("divErrorRegDiscrepancia", "ulListaRegDiscrepancia", data.errores);
                        desbloqObject();
                    } else {
                        var texto = "";
                        var locacion = "";
                        saveNextDiscrepancia();
                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log(err);
                desbloqObject();
            });



        }

    });

    //Firma Inspector
    $("#btnResetFirma").click(function () {
        $('#signature').jSignature('clear');
        $("#flgfirma").val('0');
    });

    $("#btnSaveFirma").click(function () {
        console.log($('#signature').jSignature('getData', 'image'))
    });

    $("#btnUpdateFirma").click(function () {
        $("#divFirmaEdit").hide();
        $("#divFirmaNew").show();
    });

    $("#signature").bind('change', function (e) {
        $("#flgfirma").val('1');
    });

    $("#btnCancelFirma").click(function () {
        $('#signature').jSignature('clear');
        $("#flgfirma").val('0');
        $("#divFirmaEdit").show();
        $("#divFirmaNew").hide();
    });

    //Firma Inspeccionado
    $("#btnResetFirmaInsp").click(function () {
        $('#signatureInsp').jSignature('clear');
        $("#flgfirmaInsp").val('0');
    });

    $("#btnUpdateFirmaInsp").click(function () {
        $("#divFirmaEditInsp").hide();
        $("#divFirmaNewInsp").show();
    });

    $("#signatureInsp").bind('change', function (e) {
        $("#flgfirmaInsp").val('1');
    });

    $("#btnCancelFirmaInsp").click(function () {
        $('#signatureInsp').jSignature('clear');
        $("#flgfirmaInsp").val('0');
        $("#divFirmaEditInsp").show();
        $("#divFirmaNewInsp").hide();
    });

    $("#btnPrintLista").click(function () {
        ExportarLista()
    });

    $("#btnPrintListaDiscrepancia1").click(function () {
        ExportarLista()
    });

    $("#btnPrintListaDiscrepancia2").click(function () {
        ExportarLista()
    });

});

function descargarLista() {
    if (validGeneral()) {      
           
        if (validRepresentante()) {
            saveComboGeneral();
        } else {
            $("#accordion .listapanel").removeClass("collapse").addClass("collapse in");
        }     
    } else {
        $("#accordion .listapanel").removeClass("collapse").addClass("collapse in");        
    }


}

function saveComboGeneral() {

    var datoflag = false;

    var T_GENM_INSPECCION_MEDICO = {
        XID_INSPECCION_MEDICO: $("#XID_INSPECCION_MEDICO").val(),
        XID_LISTA_VERIFICACION_DSA: $("#XID_LISTA_VERIFICACION_DSA").val(),
        XID_PROGRAMACION_MEDICO: $("#XID_PROGRAMACION_MEDICO").val(),
        ID_TIPO_LUGAR_DS: $("#ID_TIPO_LUGAR_DS").val(),
        ID_AERODROMO_INICIO: $("#ID_AERODROMO_INICIO").val(),        
        ID_HELIPUERTO_INICIO: $("#ID_HELIPUERTO_INICIO").val(),
        XDEPARTAMENTO: $("#XDEPARTAMENTO").val(),
        XPROVINCIA: $("#XPROVINCIA").val(),
        XDISTRITO: $("#XDISTRITO").val(),
        FECHA_INSPECCION: $("#FECHA_INSPECCION").data("kendoDatePicker").value(),
        HORA_INICIO: $("#HORA_INICIO").val(),
        ID_PERSONA_NATURAL: $("#ID_PERSONA_NATURAL").val(),
        OBSERVACION: $("#OBSERVACION").val(),
        FLG_SATISFACTORIA: $('#FLG_SATISFACTORIA').is(':checked') == true ? false : true,
        XID_PLAN_MEDICO: $("#XID_PLAN_MEDICO").val(),
        FLG_FIRMA_LISTA: $('#flgfirma').val() == "1" ? true : false,
        FLG_INSERTAR: 0,
        NUMERO_OI: $("#NUMERO_OI").val(),
        LATITUD_GD: $("#LATITUD_GD").val(),
        LATITUD_GMS: $("#LATITUD_GMS").val(),
        LONGITUD_GD: $("#LONGITUD_GD").val(),
        LONGITUD_GMS: $("#LONGITUD_GMS").val()
    }
    //console.log(T_GENM_INSPECCION_MEDICO);

    //Grid Representante
    var l_Representante = [];
    var gridRepresentante = $("#gridRepresentante").data("kendoGrid");
    if (gridRepresentante != null) {

        var gridRepresentante = $("#gridRepresentante").data("kendoGrid").dataSource.data();
        $.each(gridRepresentante, function (index, item) {
            var objRepresentante = {
                XID_RESPONSABLE_INSP_MEDICO: item.XID_RESPONSABLE_INSP_MEDICO,
                XID_INSPECCION_MEDICO: $("#XID_INSPECCION_MEDICO").val(),
                NOMBRES_RESP: item.NOMBRES_RESP,
                APELLIDO_PATERNO_RESP: item.APELLIDO_PATERNO_RESP,
                APELLIDO_MATERNO_RESP: item.APELLIDO_MATERNO_RESP,
                XID_TIPO_DOCUMENTO: item.XID_TIPO_DOCUMENTO,
                DESC_TIPO_DOCUMENTO: item.DESC_TIPO_DOCUMENTO,
                DESC_CARGO: item.DESC_CARGO,
                NUMERO_DOCUMENTO: item.NUMERO_DOCUMENTO,
                NUMERO_TELEFONO: item.NUMERO_TELEFONO,
                CORREO: item.CORREO
            }
            l_Representante.push(objRepresentante);
        });

    }

    console.log(l_Representante);

    


    var l_Contenido = [];
    var l_Detalle_Contenido = [];

    $("#tblContenido tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataContenido = {
            ID_RESULTADO_LISTA_DSA: $(element).find("#cmbListaResutado_" + ident + "  option:selected").val(),
            XID_INSPECCION_MEDICO: $("#XID_INSPECCION_MEDICO").val(),
            XID_CONTENIDO_LISTA_DSA: $(element).find("#XID_CONTENIDO_LISTA_DSA_" + ident).val(),
            XID_ITEM_INSP_LISTA_DSA: $(element).find("#XID_ITEM_INSP_LISTA_DSA_" + ident).val(),
            OBSERVACION: $(element).find("#OBSERVACION_" + ident).val(),
            ID_RAP_LISTA_DSA: $(element).find("#ID_RAP_LISTA_DSA_" + ident).val()
        }
        l_Contenido.push(dataContenido);


    });

    var l_Firma = [];

    l_Firma = $('#signature').jSignature('getData', 'image');

    var T_GEND_FIRMA_INSP_MEDICO = {
        XID_TIPO_DOCUMENTO: $("#o_T_GEND_FIRMA_INSP_MEDICO_XID_TIPO_DOCUMENTO").val(),
        NOMBRE_INSP: $("#o_T_GEND_FIRMA_INSP_MEDICO_NOMBRE_INSP").val(),
        APELLIDO_PATERNO_INSP: $("#o_T_GEND_FIRMA_INSP_MEDICO_APELLIDO_PATERNO_INSP").val(),
        APELLIDO_MATERNO_INSP: $("#o_T_GEND_FIRMA_INSP_MEDICO_APELLIDO_MATERNO_INSP").val(),
        DESC_TIPO_DOCUMENTO: $("#o_T_GEND_FIRMA_INSP_MEDICO_DESC_TIPO_DOCUMENTO").val(),
        DESC_CARGO: $("#o_T_GEND_FIRMA_INSP_MEDICO_DESC_CARGO").val(),
        NUMERO_DOCUMENTO: $("#o_T_GEND_FIRMA_INSP_MEDICO_NUMERO_DOCUMENTO").val(),
        NUMERO_TELEFONO: $("#o_T_GEND_FIRMA_INSP_MEDICO_NUMERO_TELEFONO").val(),
        OBSERVACION_INSP: $("#o_T_GEND_FIRMA_INSP_MEDICO_OBSERVACION_INSP").val(),
        CORREO: $("#l_Correo_Idx").data("kendoMultiSelect").value().join(),
        FLG_FIRMA_INSPECCIONADO: $('#flgfirmaInsp').val() == "1" ? true : false,
        FLG_FIRMO_INSPECCION: $('#o_T_GEND_FIRMA_INSP_MEDICO_FLG_FIRMO_INSPECCION').is(':checked') == true ? true : false,
        FOTO_INSPECCIONADO: $('#signatureInsp').jSignature('getData', 'image')[1]
    }



    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InspeccionMedico/SaveListaVerificacion',
        type: 'POST',
        data: JSON.stringify({
            o_T_GENM_INSPECCION_MEDICO: T_GENM_INSPECCION_MEDICO,
            list_Representante: l_Representante,
            list_Contenido: l_Contenido,
            l_Firma: l_Firma,
            o_T_GEND_FIRMA_INSP_MEDICO: T_GEND_FIRMA_INSP_MEDICO,
            flg_correo: false
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            //console.log(data);

            if (!data.rpta) {
                errorAddModelo("divErrorContenido", "ulListaErrorContenido", data.errores);
            } else {
                datoflag = true;

                $("#XID_INSPECCION_MEDICO").val(data.Id_Inspeccion_Lista);
                
                $(".btnadjuntararchivo").toggleEnable();
                

                //Representante
                var flgGridRepre = $('#gridRepresentante').data('kendoGrid');
                if (flgGridRepre) {
                    $('#gridRepresentante').data('kendoGrid').dataSource.read();
                    $("#gridRepresentante").data("kendoGrid").refresh();
                }
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
        return datoflag;
    });

    return datoflag;
}

function _GetInfoRepresentante() {
    if (ValidaInfoRepresentante()) {
        LimpiarRepresentante();
        $.ajax({
            dataType: "json",
            url: "/InspeccionListaDSA/GetDatosRepresentante",
            data: {
                XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddMessage("divErrorDatosResponsable", "ulListaErrorDatosResponsable", data.errores);
                    if (data.flg_conexion) {
                        $("#btnAddRepresentante").toggleDisable();
                    } else {
                        $("#NOMBRES_RESP").val('');
                        $("#APELLIDO_PATERNO_RESP").val('');
                        $("#APELLIDO_MATERNO_RESP").val('');
                        $("#NOMBRES_RESP").toggleEnable();
                        $("#APELLIDO_PATERNO_RESP").toggleEnable();
                        $("#APELLIDO_MATERNO_RESP").toggleEnable();
                        $("#btnAddRepresentante").toggleEnable();
                    }

                }
                else {
                    $('#NOMBRES_RESP').val(data.dato.NOMBRE);
                    $('#APELLIDO_PATERNO_RESP').val(data.dato.APELLIDO_PATERNO);
                    $('#APELLIDO_MATERNO_RESP').val(data.dato.APELLIDO_MATERNO);
                    $("#btnAddRepresentante").toggleEnable();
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

function ValidaInfoRepresentante() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == null || $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOCUMENTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOCUMENTO": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DOCUMENTO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    if (flg) {
        $("#divErrorDatosResponsable").hide();
    }
    else {
        $("#divErrorDatosResponsable").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosResponsable"></ul>');
        errorAddJS("divErrorDatosResponsable", "ulListaErrorDatosResponsable", objData)
    }

    return flg;
}

function loadRepresentante() {

    $("#gridRepresentante").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InspeccionMedico/ListarInspResponsable",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_INSPECCION_MEDICO').val() });
            }
        },
        schema: {
            data: "l_RESPONSABLE",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_RESPONSABLE_INSP_MEDICO: { type: "string" },
                    XID_TIPO_DOCUMENTO: { type: "string" },
                    NOMBRES_RESP: { type: "string" },
                    APELLIDO_PATERNO_RESP: { type: "string" },
                    APELLIDO_MATERNO_RESP: { type: "string" },
                    DESC_TIPO_DOCUMENTO: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    DESC_CARGO: { type: "string" },
                    NUMERO_TELEFONO: { type: "string" },
                    CORREO: { type: "string" }
                }
            }
        }

    });

    var grid = $("#gridRepresentante").kendoGrid({

        dataSource: dataSource,
        selectable: true,
        columns: [
            {
                field: "XID_RESPONSABLE_INSP_MEDICO",
                title: "XID_RESPONSABLE_INSP_MEDICO",
                hidden: true
            }, {
                field: "XID_TIPO_DOCUMENTO",
                title: "XID_TIPO_DOCUMENTO",
                hidden: true
            }, /*{
                field: "XID_CARGO",
                title: "XID_CARGO",
                hidden: true
            }, */{
                field: "NOMBRES_RESP",
                title: "NOMBRES",
                flex: 1
            }, {
                field: "APELLIDO_PATERNO_RESP",
                title: "APELLIDO PATERNO",
                flex: 1
            }, {
                field: "APELLIDO_MATERNO_RESP",
                title: "APELLIDO MATERNO",
                flex: 1
            }, {
                field: "DESC_TIPO_DOCUMENTO",
                title: "TIPO DOCUMENTO",
                flex: 1
            }, {
                field: "NUMERO_DOCUMENTO",
                title: "NUMERO DOCUMENTO",
                flex: 1
            }, {
                field: "DESC_CARGO",
                title: "CARGO",
                flex: 1
            }, {
                field: "NUMERO_TELEFONO",
                title: "NUMERO_TELEFONO",
                hidden: true
            }, {
                field: "CORREO",
                title: "CORREO",
                hidden: true
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-EliminarRepresentante' data-toggle='tooltip' data-placement='bottom' title='Eliminar Representante'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}

function LimpiarRepresentante() {

    $("#NOMBRES_RESP").val('');
    $("#APELLIDO_PATERNO_RESP").val('');
    $("#APELLIDO_MATERNO_RESP").val('');
    $("#DESC_CARGO").val('');
    $("#CORREO").val('');
    $("#NUMERO_TELEFONO").val('');

}

function AddRepresentante() {
    if (ValidaRepresentante()) {

        var gridRepresentante = $("#gridRepresentante").data("kendoGrid").dataSource.data();
        var flg = true;


        $.each(gridRepresentante, function (index, item) {
            if ($.trim(item.NUMERO_DOCUMENTO) == $.trim($("#NUMERO_DOCUMENTO").val())) {
                bootbox.alert("El representante ya está agregado");
                flg = false;
                return false;
            }
        })


        if (flg) {
            $("#gridRepresentante")
                        .data("kendoGrid")
                        .dataSource
                        .insert({
                            XID_RESPONSABLE_INSP_MEDICO: "",
                            NOMBRES_RESP: $("#NOMBRES_RESP").val(),
                            APELLIDO_PATERNO_RESP: $.trim($("#APELLIDO_PATERNO_RESP").val()),
                            APELLIDO_MATERNO_RESP: $.trim($("#APELLIDO_MATERNO_RESP").val()),
                            XID_TIPO_DOCUMENTO: $.trim($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value()),
                            DESC_TIPO_DOCUMENTO: $.trim($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").text()),
                            DESC_CARGO: $("#DESC_CARGO").val(),
                            NUMERO_DOCUMENTO: $.trim($("#NUMERO_DOCUMENTO").val()),
                            NUMERO_TELEFONO: $("#NUMERO_TELEFONO").val(),
                            CORREO: $("#CORREO").val()
                        });
            LimpiarRepresentante();
            $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value("");
            $("#NUMERO_DOCUMENTO").val("");
            $("#NOMBRES_RESP").toggleDisable();
            $("#APELLIDO_PATERNO_RESP").toggleDisable();
            $("#APELLIDO_MATERNO_RESP").toggleDisable();
            $("#btnAddRepresentante").toggleDisable();
        }
    }
}

function ValidaRepresentante() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var regex = /[\w-\.]{2,}@([\w-]{2,}\.)*([\w-]{2,}\.)[\w-]{2,4}/;

    if ($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == null || $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOCUMENTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOCUMENTO": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DOCUMENTO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }
    
    if ($("#DESC_CARGO").val().trim() == "") {
        flg = false;
        objData.push({ "DESC_CARGO": [{ ErrorMessage: "Debe ingresar el cargo" }] })
    }

    if (!regex.test($('#CORREO').val().trim())) {
        flg = false;
        objData.push({ "CORREO": [{ ErrorMessage: "Debe ingresar un correo válido" }] })
    }

    if ($("#NUMERO_TELEFONO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_TELEFONO": [{ ErrorMessage: "Debe ingresar el número de teléfono" }] })
    }

    if ($("#NOMBRES_RESP").val().trim() == "") {
        flg = false;
        objData.push({ "NOMBRES_RESP": [{ ErrorMessage: "Debe ingresar el nombre" }] })
    }

    if ($("#APELLIDO_PATERNO_RESP").val().trim() == "") {
        flg = false;
        objData.push({ "APELLIDO_PATERNO_RESP": [{ ErrorMessage: "Debe ingresar el apellido paterno" }] })
    }

    if (flg) {
        $("#divErrorDatosResponsable").hide();
    }
    else {
        $("#divErrorDatosResponsable").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosResponsable"></ul>');
        errorAddJS("divErrorDatosResponsable", "ulListaErrorDatosResponsable", objData)
    }

    return flg;

}



function getLocation() {
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(showPosition);
    } else {
        bootbox.alert("No se pudo obtener su geolocalización");
    }
}

function showPosition(position) {

    var point = new GeoPoint(position.coords.longitude, position.coords.latitude);
    $("#LATITUD_GD").val(position.coords.latitude);
    $("#LONGITUD_GD").val(position.coords.longitude);
    $("#LATITUD_GMS").val(point.getLatDeg());
    $("#LONGITUD_GMS").val(point.getLonDeg());

}