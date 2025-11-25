$(function () {
    var Id_Genero_F = $("#COMBO_GENERO").val();
    var PerfilMedExam = $("#FLG_PERFIL_MEDICO_EXAMINADOR").val();
    var PerfilMedEval = $("#FLG_PERFIL_MEDICO_EVALUADOR").val();
    var PerfilMedAuditor = $("#FLG_PERFIL_MEDICO_AUDITOR").val();
    var PerfilMedDGAC = $("#FLG_PERFIL_MEDICO_DGAC").val();
    var FlgFichaIncompleta = $("#FLG_FICHA_INCOMPLETA").val();
    var RevisadoPorMedExam = $("#FLG_REVISADO_EXAM").val();
    var RevisadoPorMedEval = $("#FLG_REVISADO_EVAL").val();
    var Calificado = $("#FLG_CALIFICADO").val();
    var Corrigiendo = $("#FLG_CORRIGIENDO").val();
    var FichaIncompleta = false;

    if (PerfilMedExam == "True" && PerfilMedEval == "True") {
        if (FlgFichaIncompleta == "True") {
            deshabilitarElementosFichaIncompleta();
        }
        else {
            if (Calificado == "False" && RevisadoPorMedExam == "False") {
                deshabilitarElementosRevisadosPorEvaluador();
            }
            else {
                if (Calificado == "False" && RevisadoPorMedExam == "True") {
                    deshabilitarElementosRevisadosPorExaminador();
                }
                else {
                    if (Calificado == "True" && RevisadoPorMedExam == "True" && RevisadoPorMedEval == "True") {
                        deshabilitarTodosLosElementos();
                    }

                }
            }    
        }      
    }
    else if (PerfilMedExam == "True") {
        deshabilitarElementosRevisadosPorEvaluador();
        if (Calificado == "True" && RevisadoPorMedEval == "True") {
            deshabilitarTodosLosElementos();
        }
        else {
            if (RevisadoPorMedExam == "True" && RevisadoPorMedEval == "False") {
                deshabilitarTodosLosElementos();
            }
            if (FlgFichaIncompleta == "True") {
                deshabilitarElementosFichaIncompleta();
            }
        }
    }
    else if (PerfilMedEval == "True") {
        deshabilitarElementosRevisadosPorExaminador();
        if (Calificado == "True" && RevisadoPorMedEval == "True") {
            deshabilitarTodosLosElementos();
        }
        if (Corrigiendo == "True" && RevisadoPorMedExam == "False") {
            deshabilitarTodosLosElementos();
        }
        if (FlgFichaIncompleta == "True") {
            deshabilitarTodosLosElementos();
        }
    }
    else if (PerfilMedDGAC == "True") {
        deshabilitarTodosLosElementos();
    }
    else if (PerfilMedAuditor == "True") {
        deshabilitarTodosLosElementos();
    }

    $(".kDropDownList").css("width", "100%").kendoDropDownList();

    $(".kComboBox").css("width", "100%").kendoComboBox({
        filter: "contains"
    });

    $(".kDatePicker").css("width", "100%").kendoDatePicker();

    $("#XID_DEPARTAMENTO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_DEPARTAMENTO",
        filter: "contains",
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());
            $.ajax({
                dataType: "json",
                url: "/FichaExamen/AjaxGetProvincias",
                data: {
                    XID_DEPARTAMENTO: dataItem.XID_DEPARTAMENTO
                },
                success: function (data) {
                    var options = [{
                        XID_PROVINCIA: "",
                        DESCRIPCION: ""
                    }];
                    $.each(data.Provincias, function (i, item) {
                        var option = {
                            XID_PROVINCIA: item.XPROVINCIA,
                            DESCRIPCION: item.DESCRIPCION
                        }
                        options.push(option)
                    });
                    var select = $("#XID_PROVINCIA").data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);

                    var lObjetoDistrito = [];
                    var multiselectDistrito = $("#XID_DISTRITO").data("kendoComboBox");
                    multiselectDistrito.setDataSource(lObjetoDistrito);
                    multiselectDistrito.value([]);
                    bloquearDesbloquearLugarNacimiento();
                }
            });
        },
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
                $("#XID_PROVINCIA").data("kendoComboBox").value(null);
                $("#XID_DISTRITO").data("kendoComboBox").value(null);
                bloquearDesbloquearLugarNacimiento();
            }
        },
    });

    $("#XID_PROVINCIA").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_PROVINCIA",
        filter: "contains",
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());
            $.ajax({
                dataType: "json",
                url: "/FichaExamen/AjaxGetDistritos",
                data: {
                    XID_PROVINCIA: dataItem.XID_PROVINCIA
                },
                success: function (data) {
                    var options = [{
                        XID_DISTRITO: "",
                        DESCRIPCION: ""
                    }];
                    $.each(data.Distritos, function (i, item) {
                        var option = {
                            XID_DISTRITO: item.XDISTRITO,
                            DESCRIPCION: item.DESCRIPCION
                        }
                        options.push(option)
                    });

                    var select = $("#XID_DISTRITO").data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);
                    bloquearDesbloquearLugarNacimiento();
                }
            });
        },
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
                $("#XID_DISTRITO").data("kendoComboBox").value(null);
                bloquearDesbloquearLugarNacimiento();
            }
        },
    });

    $("#XID_DISTRITO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_DISTRITO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
                bloquearDesbloquearLugarNacimiento();
            }
            else {
                bloquearDesbloquearLugarNacimiento();
            }
        }
    });

    $("#XID_DISTRITO_DOMICILIO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CDISTRITO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) 
                cmb.value('');
        }
    });  

    if (FlgFichaIncompleta == "True" && PerfilMedExam == "True") {
        bloquearDesbloquearLugarNacimientoExtranjero();

        if ($("#XID_TIPO_GENERO").val() == Id_Genero_F) {
            $("#FECHA_REGLA").data("kendoDatePicker").enable(true);
        }
        else {
            $("#FECHA_REGLA").data("kendoDatePicker").value("");
            $("#FECHA_REGLA").data("kendoDatePicker").enable(false);
        }
    }

    $("#XID_NACIONALIDAD").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_NACIONALIDAD",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                bloquearDesbloquearLugarNacimiento();
            }
        }
    });

    $("input[name='FLG_NACIDO_EXTRANJERO']").on("change", function () {
        bloquearDesbloquearLugarNacimientoExtranjero();
    });

    $("#XID_TIPO_GENERO").css("width", "100%").kendoDropDownList({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_GENERO",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if (this.value() == Id_Genero_F) {
                    $("#FECHA_REGLA").data("kendoDatePicker").enable(true);
                } else {
                    $("#FECHA_REGLA").data("kendoDatePicker").value("");
                    $("#FECHA_REGLA").data("kendoDatePicker").enable(false);
                }
            }
        }
    });

    var fecha = new Date();
    var aaaa = fecha.getFullYear();
    var mm = fecha.getMonth() + 1;;
    var dia = fecha.getDate();

    $("#FECHA_NACIMIENTO").css("width", "100%").kendoDatePicker({
        max: new Date(aaaa - 15, parseInt(mm) - 1, parseInt(dia)),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();

            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats)
            }
            if (value < dt.min()) {
                dt.value(dt.min())
            }
            else if (value > dt.max()) {
                dt.value(dt.max())
            }

            var fecha_ = $("#FECHA_NACIMIENTO").val();
            var dias = calcular_edad(fecha_);
            $("#EDAD").val(dias);
        }
    });

    $("#FECHA_EXAMEN").css("width", "100%").kendoDatePicker({
        max: new Date(aaaa, parseInt(mm) - 1, parseInt(dia))
    });

    $("#FECHA_VENCIMIENTO").css("width", "100%").kendoDatePicker({
        max: new Date(aaaa + 4, parseInt(mm) - 1, parseInt(dia))
    });

    $("#FECHA_REGLA").css("width", "100%").kendoDatePicker({
        max: new Date(aaaa, parseInt(mm) - 1, parseInt(dia))
    });

    $("#TALLA, #PESO").change(function () {
        calcularIMC();
    });

    $(".autoNumeric").autoNumeric('init', { vMin: '0.00', vMax: '9999.99', aSep: '', aDec: '.' });

    $(".autoNumericPresionArterial").autoNumeric('init', { vMin: '0', vMax: '300', aSep: '', aDec: '.' });

    $("#tblItemEvaluacion tr.recorrerItemEval").each(function (index, element) {

        var ident = $(this).attr("identificador");

        $("#docAdjunto_" + ident).click(function () {
            var nombreFile = $(this).data('nombre-file');
            var url = $(this).data('url') + '?FILE=' + encodeURIComponent(nombreFile);
            window.open(url);
        });

        $("#DOCUMENTO_ADJUNTO_" + ident).fileinput({
            language: 'es',
            showPreview: false,
            showUpload: false,
            showClose: false,
            showCaption: true,
            showBrowse: true,
            overwriteInitial: true,
            browseOnZoneClick: true,
            maxFileSize: 30000,
            minFileCount: 1,
            maxFileCount: 1,
            removeLabel: '',
            removeIcon: '<i class="glyphicon glyphicon-remove" style="margin-right: -15px;"></i>',
            removeTitle: 'Cancelar',
            elErrorContainer: '#kv-avatar-errors-2_' + ident,
            msgErrorClass: 'alert alert-block alert-danger',
            defaultPreviewContent: '<img src="../Content/images/default-thumbnail.jpg" alt="DOCUMENTO_ADJUNTO" style="width:160px"><div style="font-weight: 700; padding-top: 10px; padding-bottom: 10px;">Seleccione Documentación</div>',
            layoutTemplates: { main2: '{preview}' + '{remove} {browse}' },
            allowedFileExtensions: ["pdf"]
        });

        $("#BtnActualizarAdjunto_" + ident).click(function () {
            var $actualizarBtn = $(this);
            var $docBtn = $("#docAdjunto_" + ident);
            var $contenedorAdjunto = $("#contenedorAdjunto_" + ident);

            if ($actualizarBtn.text().trim() === "ACTUALIZAR") {
                $actualizarBtn.html('<span class="fa fa-times"></span>&nbsp;&nbsp;CANCELAR');
                $docBtn.hide();
                $contenedorAdjunto.show();
                $("#FlgActualizaAdjunto_" + ident).text("1");
            } else {
                $actualizarBtn.html('<span class="fa fa-file-pdf-o"></span>&nbsp;&nbsp;ACTUALIZAR');
                $docBtn.show();
                $contenedorAdjunto.hide();
                $("#FlgActualizaAdjunto_" + ident).text("0");
            }
        });
    });

    mostrarOcultarTextArea();

    $("#XID_RESTRICCION_MEDICA").data("kendoDropDownList").bind("change", function () {
        mostrarOcultarTextArea();
    });

    function mostrarOcultarTextArea() {
        var descripcion = $("#XID_RESTRICCION_MEDICA").data("kendoDropDownList").text();
        var textArea = $("#OBS_RESTRICCION");
        var charCountDiv = $("#charCountDiv");

        if (descripcion === "OTROS") {
            textArea.prop('disabled', false);
            textArea.show();
            charCountDiv.show();
        } else {
            textArea.prop('disabled', true);
            textArea.hide();
            charCountDiv.hide();
        }
    }

    function saveGeneral() {
        var formData = new FormData();
        var xid_ficha_examen = $("#XID_FICHA_EXAMEN").val();
        var xid_pers_jur_centro_med = $("#XID_PERS_JUR_CENTRO_MED").val();
        var xid_local_medico = $("#XID_LOCAL_MEDICO").val();
        var id_paciente = $("#XID_PACIENTE").val();
        var xid_tipo_documento = $("#XID_TIPO_DOCUMENTO").val();
        var numero_documento = $("#NUMERO_DOCUMENTO").val();
        var nombre = $("#NOMBRE").val();
        var apellido_paterno = $("#APELLIDO_PATERNO").val();
        var apellido_materno = $("#APELLIDO_MATERNO").val();
        var xid_nacionalidad = $("#XID_NACIONALIDAD").val();
        var fecha_nacimiento = $("#FECHA_NACIMIENTO").val();
        var edad = $("#EDAD").val();
        var xid_tipo_genero = $("#XID_TIPO_GENERO").val();
        var xid_tipo_estado_civil = $("#XID_TIPO_ESTADO_CIVIL").val();
        var xid_tipo_fisico = $("#XID_TIPO_FISICO").val();
        var xid_color_cabello = $("#XID_COLOR_CABELLO").val();
        var xid_color_ojo = $("#XID_COLOR_OJO").val();
        var xid_departamento = $("#XID_DEPARTAMENTO").val();
        var xid_provincia = $("#XID_PROVINCIA").val();
        var xid_distrito = $("#XID_DISTRITO").val();
        var lugar_nacimiento = $("#LUGAR_NACIMIENTO").val();
        var flg_nacido_extranjero = $("input[name=FLG_NACIDO_EXTRANJERO]:checked").val();
        var historia_clinica = $("#HISTORIA_CLINICA").val();
        var fecha_examen = $("#FECHA_EXAMEN").val();
        var xid_tipo_motivo_eva_lic = $("#XID_TIPO_MOTIVO_EVA_LIC").val();
        var xid_tipo_licencia = $("#XID_TIPO_LICENCIA").val();
        var xid_tipo_clase = $("#XID_TIPO_CLASE").val();
        var fecha_vencimiento = $("#FECHA_VENCIMIENTO").val();
        var direccion = $("#DIRECCION").val();
        var xid_distrito_domicilio = $("#XID_DISTRITO_DOMICILIO").val();
        var telefono = $("#TELEFONO").val();
        var celular = $("#CELULAR").val();
        var telefono_domicilio = $("#TELEFONO_DOMICILIO").val();
        var familiar_cercano = $("#FAMILIAR_CERCANO").val();
        var intolerancia_medicamento = $("#INTOLERANCIA_MEDICAMENTO").val();
        var fecha_regla = $("#FECHA_REGLA").val();
        var flg_suspendido = $("input[name=FLG_SUSPENDIDO]:checked").val();
        var motivo_suspendido = $("#MOTIVO_SUSPENDIDO").val();
        var flg_hospitalizado = $("input[name=FLG_HOSPITALIZADO]:checked").val();
        var motivo_hospitalizado = $("#MOTIVO_HOSPITALIZADO").val();
        var obs_farmaco = $("#OBS_FARMACO").val();
        var xid_restriccion_medica = $("#XID_RESTRICCION_MEDICA").val();
        var restriccion = $("#XID_RESTRICCION_MEDICA").data("kendoDropDownList").text();
        var obs_restriccion;

        if (restriccion == "OTROS") {
            obs_restriccion = $("#OBS_RESTRICCION").val();
        }
        else {
            obs_restriccion = restriccion;
        }

        var esDispensaMedica = $("#XID_TIPO_MOTIVO_EVA_LIC").data("kendoDropDownList").text();
        var flg_dispensa_medica;

        if (esDispensaMedica == "DISPENSA MEDICA") {
            flg_dispensa_medica = true;
        }
        else {
            flg_dispensa_medica = false;
        }

        var flg_revisado_exam = false;
        if (RevisadoPorMedExam == "False" && PerfilMedExam == "True")
            flg_revisado_exam = true;

        var flg_revisado_eval = false;
        if (RevisadoPorMedExam == "True" && RevisadoPorMedEval == "False" && PerfilMedEval == "True" || PerfilMedDGAC == "True")
            flg_revisado_eval = true;

        var flg_apto = $("input[name=FLG_APTO]:checked").val();
        var motivo_apto = $("#MOTIVO_APTO").val();
        var numerales_no_apto = $("#NUMERALES_NO_APTO").val();
        var xid_medico_evaluador = $("#XID_MEDICO_EVALUADOR").val();
        var flg_corrigiendo = $("#FLG_CORRIGIENDO").val();
        var sigla_centro_medico = $("#SIGLA_CENTRO_MEDICO").val();

        var listFamiliarAjax = [];
        $("#tblFamiliar tr.recorrerfamilia").each(function (index, element) {
            var ident = $(this).attr("identificador");

            var dataFamiliar = {
                XID_FICHA_EXAMEN: $("#XID_FICHA_EXAMEN").val(),
                XID_PARENTESCO: $(element).find("#XID_PARENTESCO_" + ident).val(),
                XID_ESTADO_PACIENTE: $(element).find("#XID_ESTADO_PACIENTE_" + ident + "  option:selected").val(),
                XASMA_ALERGIA: $(element).find("#ASMA_ALERGIA_" + ident + "  option:selected").val(),
                XCANCER: $(element).find("#CANCER_" + ident + "  option:selected").val(),
                XDIABETES: $(element).find("#DIABETES_" + ident + "  option:selected").val(),
                XCARDIACA: $(element).find("#CARDIACA_" + ident + "  option:selected").val(),
                XDIGESTIVA: $(element).find("#DIGESTIVA_" + ident + "  option:selected").val(),
                XRENAL: $(element).find("#RENAL_" + ident + "  option:selected").val()
            }

            listFamiliarAjax.push(dataFamiliar);
        });
        //console.log(listFamiliarAjax);

        var listEnferemedadAjax = [];
        $('select.cmbEnfermedad').each(function (index, element) {
            var ident = $(element).data("identificador");

            var T_GEND_ENFERMEDAD_FICHA = {
                XID_ENFERMEDAD_FICHA: "",
                XID_FICHA_EXAMEN: $("#XID_FICHA_EXAMEN").val(),
                XID_ENFERMEDAD: $("#XID_ENFERMEDAD_" + ident).val(),
                XID_ADVERBIO: $("#XID_ADVERBIO_" + ident).val()
            }

            listEnferemedadAjax.push(T_GEND_ENFERMEDAD_FICHA);

        });
        //console.log(listEnferemedadAjax);

        var listItemEvaluacionAjax = [];

        $("#tblItemEvaluacion tr.recorrerItemEval").each(function (index, element) {
            var ident = $(this).attr("identificador");
            //console.log(ident);

            var elementoAdjunto = document.getElementById("DOCUMENTO_ADJUNTO_" + ident);
            if (elementoAdjunto && elementoAdjunto.files.length > 0) {
                for (var i = 0; i < elementoAdjunto.files.length; i++) {
                    formData.append("ADJUNTO ITEM[" + ident + "]", elementoAdjunto.files[i]); 
                }
            }

            var dataItemEvaluacion = {
                XID_FICHA_EXAMEN: $("#XID_FICHA_EXAMEN").val(),
                XID_ITEM_EVALUACION_CLINICA: $(element).find("#XID_ITEM_EVALUACION_CLINICA_" + ident).val(),
                XID_TIPO_RESULTADO_EXAMEN: $(element).find("#XID_TIPO_RESULTADO_EXAMEN_" + ident + "  option:selected").val(),
                OBSERVACIONES: $(element).find("#OBSERVACIONES_" + ident).val(),
                XID_TIPO_CONTROL_MEDICO: $(element).find("#XID_TIPO_CONTROL_MEDICO_" + ident + "  option:selected").val(),
                XID_MEDICO_EXA_ESP: $(element).find("#XID_MEDICO_EXA_ESP_" + ident + "  option:selected").val(),
                XID_MEDICO_EXA_ESP: $(element).find("#XID_MEDICO_EXA_ESP_" + ident + "  option:selected").val(),
                FLG_ACTUALIZAR_FILE: $("#FlgActualizaAdjunto_" + ident).text().trim()
            }

            listItemEvaluacionAjax.push(dataItemEvaluacion);
        });
        //console.log(listItemEvaluacionAjax);

        var listDientePacienteAjax = [];

        $("#tblDientePaciente td.recorrerDientePaciente").each(function (index, element) {
            var ident = $(this).attr("identificador");

            var dataDientePaciente = {
                XID_FICHA_EXAMEN: $("#XID_FICHA_EXAMEN").val(),
                XID_DIENTE: $(element).find("#XID_DIENTE_" + ident).val(),
                XID_ESTADO_DIENTE: $(element).find("#XID_ESTADO_DIENTE_" + ident + "  option:selected").val(),
            }

            listDientePacienteAjax.push(dataDientePaciente);
        });

        var oEvaluacionClinica = {
            TALLA: $("#TALLA").val(),
            PESO: $("#PESO").val(),
            IMC: $("#IMC").val(),
            TEMPERATURA: $("#TEMPERATURA").val(),
            AD_500: $("#AD_500").val(),
            AI_500: $("#AI_500").val(),
            AD_1000: $("#AD_1000").val(),
            AI_1000: $("#AI_1000").val(),
            AD_2000: $("#AD_2000").val(),
            AI_2000: $("#AI_2000").val(),
            AD_3000: $("#AD_3000").val(),
            AI_3000: $("#AI_3000").val(),
            VL_OD: $("#VL_OD").val(),
            VL_OI: $("#VL_OI").val(),
            VL_CORR_D: $("#VL_CORR_D").val(),
            VL_CORR_I: $("#VL_CORR_I").val(),
            RE_D: $("#RE_D").val(),
            RE_I: $("#RE_I").val(),
            VC_CX_D: $("#VC_CX_D").val(),
            VC_CX_I: $("#VC_CX_I").val(),
            VC_CORR_D: $("#VC_CORR_D").val(),
            VC_CORR_i: $("#VC_CORR_I").val(),
            VP_S_CORR: $("#VP_S_CORR").val(),
            VP_C_CORR: $("#VP_C_CORR").val(),
            OBS_GEN_OFTALMOLOGIA: $("#OBS_GEN_OFTALMOLOGIA").val(),
            PA_S_SIS: $("#PA_S_SIS").val(),
            PA_S_DIA: $("#PA_S_DIA").val(),
            PA_DC_SIS: $("#PA_DC_SIS").val(),
            PA_DC_DIA: $("#PA_DC_DIA").val(),
            XID_TIPO_SANGRE: $("#XID_TIPO_SANGRE").val(),
            EXAM_ESPE_ADICIONALES: $("#EXAM_ESPE_ADICIONALES").val(),
            OBSERVACIONES_GENERALES: $("#OBSERVACIONES_GENERALES").val(),
            l_T_GEND_ITEM_EVAL_CLINICA_FICHA: listItemEvaluacionAjax,
            l_T_GEND_DIENTE_PACIENTE: listDientePacienteAjax,
        };

        var oFichaExamen = {
            XID_FICHA_EXAMEN: xid_ficha_examen,
            XID_TIPO_DOCUMENTO: xid_tipo_documento,
            XID_PERS_JUR_CENTRO_MED: xid_pers_jur_centro_med,
            XID_LOCAL_MEDICO: xid_local_medico,
            XID_PACIENTE: id_paciente,
            NUMERO_DOCUMENTO: numero_documento,
            NOMBRE: nombre,
            APELLIDO_PATERNO: apellido_paterno,
            APELLIDO_MATERNO: apellido_materno,
            XID_NACIONALIDAD: xid_nacionalidad,
            FECHA_NACIMIENTO: fecha_nacimiento,
            EDAD: edad,
            XID_TIPO_GENERO: xid_tipo_genero,
            XID_TIPO_ESTADO_CIVIL: xid_tipo_estado_civil,
            XID_TIPO_FISICO: xid_tipo_fisico,
            XID_COLOR_CABELLO: xid_color_cabello,
            XID_COLOR_OJO: xid_color_ojo,
            XID_DEPARTAMENTO: xid_departamento,
            XID_PROVINCIA: xid_provincia,
            XID_DISTRITO: xid_distrito,
            LUGAR_NACIMIENTO: lugar_nacimiento,
            FLG_NACIDO_EXTRANJERO: flg_nacido_extranjero,
            HISTORIA_CLINICA: historia_clinica,
            FECHA_EXAMEN: fecha_examen,
            XID_TIPO_MOTIVO_EVA_LIC: xid_tipo_motivo_eva_lic,
            XID_TIPO_LICENCIA: xid_tipo_licencia,
            XID_TIPO_CLASE: xid_tipo_clase,
            FECHA_VENCIMIENTO: fecha_vencimiento,
            DIRECCION: direccion,
            XID_DISTRITO_DOMICILIO: xid_distrito_domicilio,
            TELEFONO: telefono,
            CELULAR: celular,
            TELEFONO_DOMICILIO: telefono_domicilio,
            FAMILIAR_CERCANO: familiar_cercano,
            INTOLERANCIA_MEDICAMENTO: intolerancia_medicamento,
            FECHA_REGLA: fecha_regla,
            FLG_SUSPENDIDO: flg_suspendido,
            MOTIVO_SUSPENDIDO: motivo_suspendido,
            FLG_HOSPITALIZADO: flg_hospitalizado,
            MOTIVO_HOSPITALIZADO: motivo_hospitalizado,
            OBS_FARMACO: obs_farmaco,
            XID_RESTRICCION_MEDICA: xid_restriccion_medica,
            OBS_RESTRICCION: obs_restriccion,
            FLG_FICHA_INCOMPLETA: FichaIncompleta,
            FLG_REVISADO_EXAM: FichaIncompleta ? false : flg_revisado_exam,
            FLG_REVISADO_EVAL: flg_revisado_eval,
            FLG_PERFIL_MEDICO_EXAMINADOR: PerfilMedExam,
            FLG_PERFIL_MEDICO_EVALUADOR: PerfilMedEval,
            FLG_PERFIL_MEDICO_AUDITOR: PerfilMedAuditor,
            FLG_PERFIL_MEDICO_DGAC: PerfilMedDGAC,
            FLG_APTO: flg_apto,
            FLG_DISPENSA_MEDICA: flg_dispensa_medica,
            MOTIVO_APTO: motivo_apto,
            NUMERALES_no_apto: numerales_no_apto,
            XID_MEDICO_EVALUADOR: xid_medico_evaluador,
            FLG_CORRIGIENDO: flg_corrigiendo,
            SIGLA_CENTRO_MEDICO: sigla_centro_medico,
            l_T_GEND_FAMILIA_CLINICA: listFamiliarAjax,
            l_T_GEND_ENFERMEDAD_FICHA: listEnferemedadAjax,
            o_T_GENM_EVALUACION_CLINICA: oEvaluacionClinica
        };

        formData.append("oFichaExamen", JSON.stringify(oFichaExamen));

        $.ajax({
            type: "POST",
            data: formData,
            url: "/FichaExamen/SaveFichaExamen",
            processData: false,
            contentType: false,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.Rpta) {
                    desbloqObject();
                    errorAddModelo("divErrorFicha", "ulErrorFicha", data.Errors);
                    return;
                }
                desbloqObject();
                bootbox.alert({
                    message: '<h4 class="text-center">' + data.Message + '</h4>',
                    callback: function () {
                        bloquoteObject();
                        $(location).prop("href", "/FichaExamen/Index");
                    }
                });
            }
        });
    }

    //Persona
    $("#btnSearchPersona").click(function () {
        _GetInfoPersona();
        _GetInfoDentalPrevio();
    });

    $("#btnRefreshPersona").click(function () {
        limpiarReniec();
    });
    //Botones de pie de pagina
    $("#btnBack").bind("click", function () {
        url = "/FichaExamen/Index";
        window.location = url;
    });

    $("#SaveRegistro").click(function () {
        if (validaDatosPrincipal()) {
            saveGeneral();
        }
    });

    $("#SaveRegistroParcial").click(function () {
        if (validaDatosParcial()) {
            FichaIncompleta = true;
            saveGeneral();
        }
    });

    $("#Desbloquear").click(function () {
        habilitarCorrecionDGAC();
    });

    $("#CorrecionDGAC").click(function () {
        if (validaDatosPrincipal()) {
            saveGeneral();
        }
    });
});

function bloquearDesbloquearLugarNacimientoExtranjero() {
    var esExtranjero = $("input[name='FLG_NACIDO_EXTRANJERO']:checked").val() === "1";
    var inputLugarNacimiento = $("#LUGAR_NACIMIENTO");
    var xid_ficha_examen = $("#XID_FICHA_EXAMEN").val();

    if (esExtranjero) {
        inputLugarNacimiento.prop('disabled', false);
        if (xid_ficha_examen == "" || xid_ficha_examen == null)
            $("#LUGAR_NACIMIENTO").val('');
        $("#XID_DEPARTAMENTO").data("kendoComboBox").value(null);
        $("#XID_PROVINCIA").data("kendoComboBox").value(null);
        $("#XID_DISTRITO").data("kendoComboBox").value(null);
        $("#XID_DEPARTAMENTO").data("kendoComboBox").enable(false);
        $("#XID_PROVINCIA").data("kendoComboBox").enable(false);
        $("#XID_DISTRITO").data("kendoComboBox").enable(false);
    } else {
        inputLugarNacimiento.prop('disabled', true);
        $("#XID_DEPARTAMENTO").data("kendoComboBox").enable(true);
        $("#XID_PROVINCIA").data("kendoComboBox").enable(true);
        $("#XID_DISTRITO").data("kendoComboBox").enable(true);
    }
}

function bloquearDesbloquearLugarNacimiento() {
    var nacionalidad = $("#XID_NACIONALIDAD").data("kendoComboBox").text();
    var nacionalidadesBloqueadoras = ["PERUANA", "PERUANO", "PERU - U.S.A.", "SUIZO PERUANA"];
    var departamento = $("#XID_DEPARTAMENTO").data("kendoComboBox").text();
    var provincia = $("#XID_PROVINCIA").data("kendoComboBox").text();
    var distrito = $("#XID_DISTRITO").data("kendoComboBox").text();

    var lugarNacimiento = distrito + "/" + provincia + "/" + departamento;
    var inputLugarNacimiento = $("#LUGAR_NACIMIENTO");

    if (nacionalidad != '') {
        if (nacionalidadesBloqueadoras.includes(nacionalidad)) {
            inputLugarNacimiento.prop('disabled', true);
            if (departamento != '')
                inputLugarNacimiento.val(lugarNacimiento);
            $("#XID_DEPARTAMENTO").data("kendoComboBox").enable(true);
            $("#XID_PROVINCIA").data("kendoComboBox").enable(true);
            $("#XID_DISTRITO").data("kendoComboBox").enable(true);
            $("input[name='FLG_NACIDO_EXTRANJERO'][value='False']").prop('checked', true);
        } else {
            inputLugarNacimiento.prop('disabled', false);
            $("#XID_DEPARTAMENTO").data("kendoComboBox").enable(false);
            $("#XID_PROVINCIA").data("kendoComboBox").enable(false);
            $("#XID_DISTRITO").data("kendoComboBox").enable(false);
            $("input[name='FLG_NACIDO_EXTRANJERO'][value='True']").prop('checked', true);
        }
    }
}

function divErrFichaExamen(err) {
    var errors = "";
    console.log(err);
    $("#frmFicha").find(".form-group").removeClass("has-error");
    $("#frmFicha").find(".form-group").find(".help-block").remove();
    $("#frmFicha").find(".mobile").find(".help-block").remove();
    $("#divErrorFicha").hide();
    $("#ulErrorFicha").empty("");

    $.each(err, function (key, value) {
        $.each(value, function (key, value) {
            console.log('key: ' + key);
            console.log('value: ' + value);
            for (var i = 0; i < value.length; i++) {
                if (key == "*") {
                    $("#ulErrorFicha").append("<li>" + value + "</li>");
                } else {
                    $("#" + key).parents(".form-group").addClass("has-error");
                    if ($("#" + key).closest(".col-md-7").length > 0) {
                        $("#" + key).after('<span class="help-block">' + value[i].ErrorMessage + '</span>');
                    }
                    else {
                        $("#" + key).parents(".form-group").append('<span class="help-block">' + value[i].ErrorMessage + '</span>');
                        $(".mobile." + key).append('<span class="help-block text-danger">' + value[i].ErrorMessage + '</span>');
                    }
                }
            }
            $("#divErrorFicha").show();
        });
    });
}

function countChar(ctrl, max) {
    var len = ctrl.value.length;
    if (len >= max) {
        ctrl.value = ctrl.value.substring(0, max);
        $(ctrl).parent().find(".char-num").text(0)
    } else {
        $(ctrl).parent().find(".char-num").text(max - len);
    }
}

function validaDatosPrincipal() {
    var PerfilMedEval = $("#FLG_PERFIL_MEDICO_EVALUADOR").val();
    var RevisadoPorMedExam = $("#FLG_REVISADO_EXAM").val();
    var RevisadoPorMedEval = $("#FLG_REVISADO_EVAL").val();
    var nacionalidad = $("#XID_NACIONALIDAD").data("kendoComboBox").text();
    var nacionalidadesBloqueadoras = ["PERUANA", "PERUANO", "PERU - U.S.A.", "SUIZO PERUANA"];
    var restriccion = $("#XID_RESTRICCION_MEDICA").data("kendoDropDownList").text();
    var Id_Genero_F = $("#COMBO_GENERO").val();
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_TIPO_DOCUMENTO").val() == null || $("#XID_TIPO_DOCUMENTO").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_DOCUMENTO": [{ ErrorMessage: "El campo tipo documento es obligatorio." }] });
    }
    if ($("#NUMERO_DOCUMENTO").val() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "El campo número documento es obligatorio." }] })
    }
    if ($("#NOMBRE").val() == "") {
        flg = false;
        objData.push({ "NOMBRE": [{ ErrorMessage: "El campo nombres es obligatorio." }] })
    }
    if ($("#APELLIDO_PATERNO").val() == "") {
        flg = false;
        objData.push({ "APELLIDO_PATERNO": [{ ErrorMessage: "El campo apellido paterno es obligatorio." }] })
    }
    if ($("#XID_NACIONALIDAD").val() == null || $("#XID_NACIONALIDAD").val() == "") {
        flg = false;
        objData.push({ "XID_NACIONALIDAD": [{ ErrorMessage: "El campo nacionalidad es obligatorio." }] })
    }
    if ($("#XID_NACIONALIDAD").val() != "" && nacionalidades.indexOf($("#XID_NACIONALIDAD").val()) === -1) {
        flg = false;
        objData.push({ "XID_NACIONALIDAD": [{ ErrorMessage: "El valor ingresado no es valido." }] })
    }
    if ($("#FECHA_NACIMIENTO").data("kendoDatePicker").value() == null) {
        flg = false;
        objData.push({ "FECHA_NACIMIENTO": [{ ErrorMessage: "El campo fecha nacimiento es obligatorio o ha ingresado mal la fecha. Insertar en formato DD/MM/AAAA" }] })
    }
    if ($("#XID_TIPO_GENERO").val() == null || $("#XID_TIPO_GENERO").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_GENERO": [{ ErrorMessage: "El campo sexo es obligatorio." }] })
    }
    if ($("#XID_TIPO_ESTADO_CIVIL").val() == null || $("#XID_TIPO_ESTADO_CIVIL").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_ESTADO_CIVIL": [{ ErrorMessage: "El campo estado civil es obligatorio." }] })
    }
    if ($("#XID_TIPO_FISICO").val() == null || $("#XID_TIPO_FISICO").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_FISICO": [{ ErrorMessage: "El campo descripción física es obligatorio." }] })
    }
    if ($("#XID_COLOR_CABELLO").val() == null || $("#XID_COLOR_CABELLO").val() == "") {
        flg = false;
        objData.push({ "XID_COLOR_CABELLO": [{ ErrorMessage: "El campo color de cabello es obligatorio." }] })
    }
    if ($("#XID_COLOR_OJO").val() == null || $("#XID_COLOR_OJO").val() == "") {
        flg = false;
        objData.push({ "XID_COLOR_OJO": [{ ErrorMessage: "El campo color de ojos es obligatorio." }] })
    }
    if (nacionalidadesBloqueadoras.includes(nacionalidad)) {
        if ($("input[name='FLG_NACIDO_EXTRANJERO']:checked").val() == "False") {
            if ($("#XID_DEPARTAMENTO").val() == null || $("#XID_DEPARTAMENTO").val() == "") {
                flg = false;
                objData.push({ "XID_DEPARTAMENTO": [{ ErrorMessage: "El campo departamento es obligatorio." }] })
            }
            if ($("#XID_DEPARTAMENTO").val() != "" && departamentos.indexOf($("#XID_DEPARTAMENTO").val()) === -1) {
                flg = false;
                objData.push({ "XID_DEPARTAMENTO": [{ ErrorMessage: "El valor ingresado no es valido." }] })
            }
            if ($("#XID_PROVINCIA").val() == null || $("#XID_PROVINCIA").val() == "") {
                flg = false;
                objData.push({ "XID_PROVINCIA": [{ ErrorMessage: "El campo provincia es obligatorio." }] })
            }
            if ($("#XID_PROVINCIA").val() != "" && provincias.indexOf($("#XID_PROVINCIA").val()) === -1) {
                flg = false;
                objData.push({ "XID_PROVINCIA": [{ ErrorMessage: "El valor ingresado no es valido." }] })
            }
            if ($("#XID_DISTRITO").val() == null || $("#XID_DISTRITO").val() == "") {
                flg = false;
                objData.push({ "XID_DISTRITO": [{ ErrorMessage: "El campo distrito es obligatorio." }] })
            }
            if ($("#XID_DISTRITO").val() != "" && distritos.indexOf($("#XID_DISTRITO").val()) === -1) {
                flg = false;
                objData.push({ "XID_DISTRITO": [{ ErrorMessage: "El valor ingresado no es valido." }] })
            }
        }
    }
    if ($("#LUGAR_NACIMIENTO").val() == null || $("#LUGAR_NACIMIENTO").val() == "") {
        flg = false;
        objData.push({ "LUGAR_NACIMIENTO": [{ ErrorMessage: "El campo lugar de nacimiento es obligatorio." }] })
    }
    if ($("#HISTORIA_CLINICA").val() == null || $("#HISTORIA_CLINICA").val() == "") {
        flg = false;
        objData.push({ "HISTORIA_CLINICA": [{ ErrorMessage: "El campo número de historia clinica es obligatorio." }] })
    }
    if ($("#FECHA_EXAMEN").data("kendoDatePicker").value() == null) {
        flg = false;
        objData.push({ "FECHA_EXAMEN": [{ ErrorMessage: "El campo fecha examen es obligatorio o ha ingresado mal la fecha. Insertar en formato DD/MM/AAAA" }] })
    }
    if ($("#XID_TIPO_MOTIVO_EVA_LIC").val() == null || $("#XID_TIPO_MOTIVO_EVA_LIC").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_MOTIVO_EVA_LIC": [{ ErrorMessage: "El campo motivo examen es obligatorio." }] })
    }
    else {
        var DispensaMed = $("#FLG_DISPENSA_MEDICA").val();
        //console.log(DispensaMed)
        if (DispensaMed == "true") {
            var esDispensaMedica = $("#XID_TIPO_MOTIVO_EVA_LIC").data("kendoDropDownList").text();
            if (esDispensaMedica != "DISPENSA MEDICA") {
                flg = false;
                objData.push({ "XID_TIPO_MOTIVO_EVA_LIC": [{ ErrorMessage: "En el campo motivo examen debe seleccionar DISPENSA MEDICA." }] })
            }
        }
    }
    if ($("#XID_TIPO_LICENCIA").val() == null || $("#XID_TIPO_LICENCIA").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_LICENCIA": [{ ErrorMessage: "El campo especialidad es obligatorio." }] })
    }
    if ($("#XID_TIPO_LICENCIA").val() != "" && especialidadesAereas.indexOf($("#XID_TIPO_LICENCIA").val()) === -1) {
        flg = false;
        objData.push({ "XID_TIPO_LICENCIA": [{ ErrorMessage: "El valor ingresado no es valido." }] })
    }
    if ($("#XID_TIPO_CLASE").val() == null || $("#XID_TIPO_CLASE").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_CLASE": [{ ErrorMessage: "El campo clase es obligatorio." }] })
    }
    if ($("#FECHA_VENCIMIENTO").data("kendoDatePicker").value() == null) {
        flg = false;
        objData.push({ "FECHA_VENCIMIENTO": [{ ErrorMessage: "El campo fecha de vencimiento es obligatorio o ha ingresado mal la fecha. Insertar en formato DD/MM/AAAA." }] })
    }
    if ($("#DIRECCION").val() == "") {
        flg = false;
        objData.push({ "DIRECCION": [{ ErrorMessage: "El campo dirección es obligatorio." }] })
    }
    if ($("#XID_DISTRITO_DOMICILIO").val() == null || $("#XID_DISTRITO_DOMICILIO").val() == "") {
        flg = false;
        objData.push({ "XID_DISTRITO_DOMICILIO": [{ ErrorMessage: "El campo distrito es obligatorio." }] })
    }
    if ($("#XID_DISTRITO_DOMICILIO").val() != "" && distritosDomicilio.indexOf($("#XID_DISTRITO_DOMICILIO").val()) === -1) {
        flg = false;
        objData.push({ "XID_DISTRITO_DOMICILIO": [{ ErrorMessage: "El valor ingresado no es valido." }] })
    }
    if ($("#TELEFONO").val() != "" && !esNumero($("#TELEFONO").val())) {
        flg = false;
        objData.push({ "TELEFONO": [{ ErrorMessage: "El campo télefono debe contener solo números." }] });
    }
    if ($("#CELULAR").val() == "") {
        flg = false;
        objData.push({ "CELULAR": [{ ErrorMessage: "El campo celular es obligatorio." }] })
    }
    if ($("#CELULAR").val() != "" && !esNumero($("#CELULAR").val())) {
        flg = false;
        objData.push({ "CELULAR": [{ ErrorMessage: "El campo celular debe contener solo números." }] });
    }
    if ($("#TELEFONO_DOMICILIO").val() == "") {
        flg = false;
        objData.push({ "TELEFONO_DOMICILIO": [{ ErrorMessage: "El campo télefono familiar más cercano es obligatorio." }] })
    }
    if ($("#TELEFONO_DOMICILIO").val() != "" && !esNumero($("#TELEFONO_DOMICILIO").val())) {
        flg = false;
        objData.push({ "TELEFONO_DOMICILIO": [{ ErrorMessage: "El campo telefono familiar más cercano debe contener solo números." }] });
    }
    if ($("#FAMILIAR_CERCANO").val() == "") {
        flg = false;
        objData.push({ "FAMILIAR_CERCANO": [{ ErrorMessage: "El campo nombre de familiar más cercano es obligatorio." }] })
    }
    if ($("#INTOLERANCIA_MEDICAMENTO").val() == "") {
        flg = false;
        objData.push({ "INTOLERANCIA_MEDICAMENTO": [{ ErrorMessage: "El campo intolerancia a los medicamentos es obligatorio." }] })
    }
    if ($("#XID_TIPO_GENERO").val() == Id_Genero_F) {
        if ($("#FECHA_REGLA").data("kendoDatePicker").value() == null) {
            flg = false;
            objData.push({ "FECHA_REGLA": [{ ErrorMessage: "El campo fecha de la última regla es obligatorio o ha ingresado mal la fecha. Insertar en formato DD/MM/AAAA" }] })
        }
    }
    if ($("input[name='FLG_SUSPENDIDO']:checked").val() == "True") {
        if ($("#MOTIVO_SUSPENDIDO").val() == "") {
            flg = false;
            objData.push({ "MOTIVO_SUSPENDIDO": [{ ErrorMessage: "El campo motivo es obligatorio." }] })
        }
    }
    if ($("input[name='FLG_HOSPITALIZADO']:checked").val() == "True") {
        if ($("#MOTIVO_HOSPITALIZADO").val() == "") {
            flg = false;
            objData.push({ "MOTIVO_HOSPITALIZADO": [{ ErrorMessage: "El campo motivo es obligatorio." }] })
        }
    }
    if ($("#OBS_FARMACO").val() == "") {
        flg = false;
        objData.push({ "OBS_FARMACO": [{ ErrorMessage: "El campo si usted esta usando farmacos indicados o no indicados o medicina alternativa o tradicional es obligatorio." }] })
    }
    if ($("#TALLA").val() == "") {
        flg = false;
        objData.push({ "TALLA": [{ ErrorMessage: "Se debe de ingresar la talla." }] })
    }
    if ($("#PESO").val() == "") {
        flg = false;
        objData.push({ "PESO": [{ ErrorMessage: "Se debe de ingresar el peso." }] })
    }
    if ($("#IMC").val() == "") {
        flg = false;
        objData.push({ "IMC": [{ ErrorMessage: "Se debe de ingresar el IMC." }] })
    }
    if ($("#TEMPERATURA").val() == "") {
        flg = false;
        objData.push({ "TEMPERATURA": [{ ErrorMessage: "Se debe de ingresar la temperatura." }] })
    }
    if ($("#VL_OD").val() == "") {
        flg = false;
        objData.push({ "VL_OD": [{ ErrorMessage: "El campo es obligatorio." }] })
    }
    if ($("#VL_OI").val() == "") {
        flg = false;
        objData.push({ "VL_OI": [{ ErrorMessage: "El campo es obligatorio." }] })
    }
    if ($("#VC_CX_D").val() == "") {
        flg = false;
        objData.push({ "VC_CX_D": [{ ErrorMessage: "El campo es obligatorio." }] })
    }
    if ($("#VC_CX_I").val() == "") {
        flg = false;
        objData.push({ "VC_CX_I": [{ ErrorMessage: "El campo es obligatorio." }] })
    }
    if ($("#PA_S_SIS").val() == "") {
        flg = false;
        objData.push({ "PA_S_SIS": [{ ErrorMessage: "El campo es obligatorio." }] })
    }
    if ($("#PA_DC_SIS").val() == "") {
        flg = false;
        objData.push({ "PA_DC_SIS": [{ ErrorMessage: "El campo es obligatorio." }] })
    }
    if ($("#PA_S_DIA").val() == "") {
        flg = false;
        objData.push({ "PA_S_DIA": [{ ErrorMessage: "El campo es obligatorio." }] })
    }
    if ($("#PA_DC_DIA").val() == "") {
        flg = false;
        objData.push({ "PA_DC_DIA": [{ ErrorMessage: "El campo es obligatorio." }] })
    }
    if ($("#XID_RESTRICCION_MEDICA").val() == null || $("#XID_RESTRICCION_MEDICA").val() == "") {
        flg = false;
        objData.push({ "XID_RESTRICCION_MEDICA": [{ ErrorMessage: "El campo restricción médica es obligatorio." }] })
    }
    if (restriccion == "OTROS") {
        if ($("#OBS_RESTRICCION").val() == null || $("#OBS_RESTRICCION").val().trim() === "") {
            flg = false;
            objData.push({ "OBS_RESTRICCION": [{ ErrorMessage: "Debe detallar la restricción médica." }] });
        }
    }
    if (PerfilMedEval == "True" && RevisadoPorMedExam == "True" && RevisadoPorMedEval == "False") {
        if ($("#MOTIVO_APTO").val() == "") {
            flg = false;
            objData.push({ "MOTIVO_APTO": [{ ErrorMessage: "El campo motivo es obligatorio." }] })
        }
        if ($("input[name='FLG_APTO']:checked").val() == "False") {
            if ($("#NUMERALES_NO_APTO").val() == "") {
                flg = false;
                objData.push({ "NUMERALES_NO_APTO": [{ ErrorMessage: "El campo motivo es obligatorio, debe de ingresar los numerales por los cuales no es apto" }] })
            }
        }
        if ($("#XID_MEDICO_EVALUADOR").val() == null || $("#XID_MEDICO_EVALUADOR").val() == "") {
            flg = false;
            objData.push({ "XID_MEDICO_EVALUADOR": [{ ErrorMessage: "El campo medico evaluador es obligatorio." }] })
        }
    }
    $("#tblItemEvaluacion tr.recorrerItemEval").each(function (index, element) {
        var ident = $(this).attr("identificador");
        if ((ident >= 0 && ident < 42) || (ident > 42 && ident < 47) || (ident > 47 && ident <= 50)) {
            if ($("#XID_TIPO_RESULTADO_EXAMEN_" + ident).val() != "" && resultadosExamen1.indexOf($("#XID_TIPO_RESULTADO_EXAMEN_" + ident).val()) === -1) {
                flg = false;
                objData.push({ ["XID_TIPO_RESULTADO_EXAMEN_" + ident]: [{ ErrorMessage: "El valor ingresado no es valido." }] })
            } 
            if ($("#XID_TIPO_RESULTADO_EXAMEN_" + ident + " option:selected").text() != "NO EVALUADO") {
                if ($("#XID_MEDICO_EXA_ESP_" + ident).val() == "") {
                    flg = false;
                    objData.push({ ["XID_MEDICO_EXA_ESP_" + ident]: [{ ErrorMessage: "Debe seleccionar un médico." }] })
                }
            }
        }
        if (ident == 42 || ident == 47) {
            if ($("#XID_TIPO_RESULTADO_EXAMEN_" + ident).val() != "" && resultadosExamen2.indexOf($("#XID_TIPO_RESULTADO_EXAMEN_" + ident).val()) === -1) {
                flg = false;
                objData.push({ ["XID_TIPO_RESULTADO_EXAMEN_" + ident]: [{ ErrorMessage: "El valor ingresado no es valido." }] })
            }
        }
        if ($("#XID_TIPO_CONTROL_MEDICO_" + ident).val() != "" && listaControl.indexOf($("#XID_TIPO_CONTROL_MEDICO_" + ident).val()) === -1) {
            flg = false;
            objData.push({ ["XID_TIPO_CONTROL_MEDICO_" + ident]: [{ ErrorMessage: "El valor ingresado no es valido." }] })
        }
        if (ident <= 40) {
            if ($("#XID_MEDICO_EXA_ESP_" + ident).val() != "" && listaMedicos.indexOf($("#XID_MEDICO_EXA_ESP_" + ident).val()) === -1) {
                flg = false;
                objData.push({ ["XID_MEDICO_EXA_ESP_" + ident]: [{ ErrorMessage: "El valor ingresado no es valido." }] })
            }
        }
        if (ident >= 41 && ident <= 50) {
            if ($("#FlgActualizaAdjunto_" + ident).text().trim() == "1" && document.getElementById("DOCUMENTO_ADJUNTO_" + ident).files.length == 0 && $("#docAdjunto_" + ident).text().trim() != "") {
                $("#FlgActualizaAdjunto_" + ident).text("0");
                //flg = false;
                //$('#contenedoradjunto_' + ident).addclass("valerror");
                //objdata.push({ ["contenedoradjunto_" + ident]: [{ errormessage: "no se ha adjuntado ningún documento." }] })
            }
        }
    });
    $("#tblDientePaciente td.recorrerDientePaciente").each(function (index, element) {
        var ident = $(this).attr("identificador");

        if ($("#XID_ESTADO_DIENTE_" + ident).val() != "" && listaEstadoDiente.indexOf($("#XID_ESTADO_DIENTE_" + ident).val()) === -1) {
            flg = false;
            objData.push({ ["XID_ESTADO_DIENTE_" + ident]: [{ ErrorMessage: "El valor ingresado no es valido." }] })
        }
    });
    if (flg) {
        $("#divErrorFicha").hide();
    } else {
        divErrFichaExamen(objData);
    }
    return flg;
};

function validaDatosParcial() {
    var PerfilMedEval = $("#FLG_PERFIL_MEDICO_EVALUADOR").val();
    var RevisadoPorMedEval = $("#FLG_REVISADO_EVAL").val();
    var nacionalidad = $("#XID_NACIONALIDAD").data("kendoComboBox").text();
    var nacionalidadesBloqueadoras = ["PERUANA", "PERUANO", "PERU - U.S.A.", "SUIZO PERUANA"];
    var restriccion = $("#XID_RESTRICCION_MEDICA").data("kendoDropDownList").text();
    var Id_Genero_F = $("#COMBO_GENERO").val();
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#XID_TIPO_DOCUMENTO").val() == null || $("#XID_TIPO_DOCUMENTO").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_DOCUMENTO": [{ ErrorMessage: "El campo tipo documento es obligatorio." }] });
    }
    if ($("#NUMERO_DOCUMENTO").val() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "El campo número documento es obligatorio." }] })
    }
    if ($("#NOMBRE").val() == "") {
        flg = false;
        objData.push({ "NOMBRE": [{ ErrorMessage: "El campo nombres es obligatorio." }] })
    }
    if ($("#APELLIDO_PATERNO").val() == "") {
        flg = false;
        objData.push({ "APELLIDO_PATERNO": [{ ErrorMessage: "El campo apellido paterno es obligatorio." }] })
    }
    if ($("#XID_NACIONALIDAD").val() == null || $("#XID_NACIONALIDAD").val() == "") {
        flg = false;
        objData.push({ "XID_NACIONALIDAD": [{ ErrorMessage: "El campo nacionalidad es obligatorio." }] })
    }
    if ($("#XID_NACIONALIDAD").val() != "" && nacionalidades.indexOf($("#XID_NACIONALIDAD").val()) === -1) {
        flg = false;
        objData.push({ "XID_NACIONALIDAD": [{ ErrorMessage: "El valor ingresado no es valido." }] })
    }
    if ($("#FECHA_NACIMIENTO").data("kendoDatePicker").value() == null) {
        flg = false;
        objData.push({ "FECHA_NACIMIENTO": [{ ErrorMessage: "El campo fecha nacimiento es obligatorio o ha ingresado mal la fecha. Insertar en formato DD/MM/AAAA" }] })
    }
    if ($("#XID_TIPO_GENERO").val() == null || $("#XID_TIPO_GENERO").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_GENERO": [{ ErrorMessage: "El campo sexo es obligatorio." }] })
    }
    if ($("#XID_TIPO_ESTADO_CIVIL").val() == null || $("#XID_TIPO_ESTADO_CIVIL").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_ESTADO_CIVIL": [{ ErrorMessage: "El campo estado civil es obligatorio." }] })
    }
    if ($("#XID_TIPO_FISICO").val() == null || $("#XID_TIPO_FISICO").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_FISICO": [{ ErrorMessage: "El campo descripción física es obligatorio." }] })
    }
    if ($("#XID_COLOR_CABELLO").val() == null || $("#XID_COLOR_CABELLO").val() == "") {
        flg = false;
        objData.push({ "XID_COLOR_CABELLO": [{ ErrorMessage: "El campo color de cabello es obligatorio." }] })
    }
    if ($("#XID_COLOR_OJO").val() == null || $("#XID_COLOR_OJO").val() == "") {
        flg = false;
        objData.push({ "XID_COLOR_OJO": [{ ErrorMessage: "El campo color de ojos es obligatorio." }] })
    }
    if (nacionalidadesBloqueadoras.includes(nacionalidad)) {
        if ($("input[name='FLG_NACIDO_EXTRANJERO']:checked").val() == "False") {
            if ($("#XID_DEPARTAMENTO").val() == null || $("#XID_DEPARTAMENTO").val() == "") {
                flg = false;
                objData.push({ "XID_DEPARTAMENTO": [{ ErrorMessage: "El campo departamento es obligatorio." }] })
            }
            if ($("#XID_DEPARTAMENTO").val() != "" && departamentos.indexOf($("#XID_DEPARTAMENTO").val()) === -1) {
                flg = false;
                objData.push({ "XID_DEPARTAMENTO": [{ ErrorMessage: "El valor ingresado no es valido." }] })
            }
            if ($("#XID_PROVINCIA").val() == null || $("#XID_PROVINCIA").val() == "") {
                flg = false;
                objData.push({ "XID_PROVINCIA": [{ ErrorMessage: "El campo provincia es obligatorio." }] })
            }
            if ($("#XID_PROVINCIA").val() != "" && provincias.indexOf($("#XID_PROVINCIA").val()) === -1) {
                flg = false;
                objData.push({ "XID_PROVINCIA": [{ ErrorMessage: "El valor ingresado no es valido." }] })
            }
            if ($("#XID_DISTRITO").val() == null || $("#XID_DISTRITO").val() == "") {
                flg = false;
                objData.push({ "XID_DISTRITO": [{ ErrorMessage: "El campo distrito es obligatorio." }] })
            }
            if ($("#XID_DISTRITO").val() != "" && distritos.indexOf($("#XID_DISTRITO").val()) === -1) {
                flg = false;
                objData.push({ "XID_DISTRITO": [{ ErrorMessage: "El valor ingresado no es valido." }] })
            }
        }
    }
    if ($("#LUGAR_NACIMIENTO").val() == null || $("#LUGAR_NACIMIENTO").val() == "") {
        flg = false;
        objData.push({ "LUGAR_NACIMIENTO": [{ ErrorMessage: "El campo lugar de nacimiento es obligatorio." }] })
    }
    if ($("#HISTORIA_CLINICA").val() == null || $("#HISTORIA_CLINICA").val() == "") {
        flg = false;
        objData.push({ "HISTORIA_CLINICA": [{ ErrorMessage: "El campo número de historia clinica es obligatorio." }] })
    }
    if ($("#FECHA_EXAMEN").data("kendoDatePicker").value() == null) {
        flg = false;
        objData.push({ "FECHA_EXAMEN": [{ ErrorMessage: "El campo fecha examen es obligatorio o ha ingresado mal la fecha. Insertar en formato DD/MM/AAAA" }] })
    }
    if ($("#XID_TIPO_MOTIVO_EVA_LIC").val() == null || $("#XID_TIPO_MOTIVO_EVA_LIC").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_MOTIVO_EVA_LIC": [{ ErrorMessage: "El campo motivo examen es obligatorio." }] })
    }
    else {
        var DispensaMed = $("#FLG_DISPENSA_MEDICA").val();
        //console.log(DispensaMed)
        if (DispensaMed == "true") {
            var esDispensaMedica = $("#XID_TIPO_MOTIVO_EVA_LIC").data("kendoDropDownList").text();
            if (esDispensaMedica != "DISPENSA MEDICA") {
                flg = false;
                objData.push({ "XID_TIPO_MOTIVO_EVA_LIC": [{ ErrorMessage: "En el campo motivo examen debe seleccionar DISPENSA MEDICA." }] })
            }
        }
    }
    if ($("#XID_TIPO_LICENCIA").val() == null || $("#XID_TIPO_LICENCIA").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_LICENCIA": [{ ErrorMessage: "El campo especialidad es obligatorio." }] })
    }
    if ($("#XID_TIPO_LICENCIA").val() != "" && especialidadesAereas.indexOf($("#XID_TIPO_LICENCIA").val()) === -1) {
        flg = false;
        objData.push({ "XID_TIPO_LICENCIA": [{ ErrorMessage: "El valor ingresado no es valido." }] })
    }
    if ($("#XID_TIPO_CLASE").val() == null || $("#XID_TIPO_CLASE").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_CLASE": [{ ErrorMessage: "El campo clase es obligatorio." }] })
    }
    if ($("#FECHA_VENCIMIENTO").data("kendoDatePicker").value() == null) {
        flg = false;
        objData.push({ "FECHA_VENCIMIENTO": [{ ErrorMessage: "El campo fecha de vencimiento es obligatorio o ha ingresado mal la fecha. Insertar en formato DD/MM/AAAA." }] })
    }
    if ($("#XID_DISTRITO_DOMICILIO").val() == null) {
        flg = false;
        objData.push({ "XID_DISTRITO_DOMICILIO": [{ ErrorMessage: "El campo distrito no es válido, seleccione uno de la lista." }] })
    }
    if ($("#XID_DISTRITO_DOMICILIO").val() != "" && distritosDomicilio.indexOf($("#XID_DISTRITO_DOMICILIO").val()) === -1) {
        flg = false;
        objData.push({ "XID_DISTRITO_DOMICILIO": [{ ErrorMessage: "El valor ingresado no es valido." }] })
    }
    if ($("#TELEFONO").val() != "" && !esNumero($("#TELEFONO").val())) {
        flg = false;
        objData.push({ "TELEFONO": [{ ErrorMessage: "El campo télefono debe contener solo números." }] });
    }
    if ($("#CELULAR").val() != "" && !esNumero($("#CELULAR").val())) {
        flg = false;
        objData.push({ "CELULAR": [{ ErrorMessage: "El campo celular debe contener solo números." }] });
    }
    if ($("#TELEFONO_DOMICILIO").val() != "" && !esNumero($("#TELEFONO_DOMICILIO").val())) {
        flg = false;
        objData.push({ "TELEFONO_DOMICILIO": [{ ErrorMessage: "El campo telefono familiar más cercano debe contener solo números." }] });
    }
    if ($("input[name='FLG_SUSPENDIDO']:checked").val() == "True") {
        if ($("#MOTIVO_SUSPENDIDO").val() == "") {
            flg = false;
            objData.push({ "MOTIVO_SUSPENDIDO": [{ ErrorMessage: "El campo motivo es obligatorio." }] })
        }
    }
    if ($("input[name='FLG_HOSPITALIZADO']:checked").val() == "True") {
        if ($("#MOTIVO_HOSPITALIZADO").val() == "") {
            flg = false;
            objData.push({ "MOTIVO_HOSPITALIZADO": [{ ErrorMessage: "El campo motivo es obligatorio." }] })
        }
    }
    if (restriccion == "OTROS") {
        if ($("#OBS_RESTRICCION").val() == null || $("#OBS_RESTRICCION").val().trim() === "") {
            flg = false;
            objData.push({ "OBS_RESTRICCION": [{ ErrorMessage: "Debe detallar la restricción médica." }] });
        }
    }
    $("#tblItemEvaluacion tr.recorrerItemEval").each(function (index, element) {
        var ident = $(this).attr("identificador");
        //console.log(ident)

        if ((ident >= 0 && ident < 42) || (ident > 42 && ident < 47) || (ident > 47 && ident <= 50)) {
            if ($("#XID_TIPO_RESULTADO_EXAMEN_" + ident).val() != "" && resultadosExamen1.indexOf($("#XID_TIPO_RESULTADO_EXAMEN_" + ident).val()) === -1) {
                flg = false;
                objData.push({ ["XID_TIPO_RESULTADO_EXAMEN_" + ident]: [{ ErrorMessage: "El valor ingresado no es valido." }] })
            }
        }
        if (ident == 42 || ident == 47) {
            if ($("#XID_TIPO_RESULTADO_EXAMEN_" + ident).val() != "" && resultadosExamen2.indexOf($("#XID_TIPO_RESULTADO_EXAMEN_" + ident).val()) === -1) {
                flg = false;
                objData.push({ ["XID_TIPO_RESULTADO_EXAMEN_" + ident]: [{ ErrorMessage: "El valor ingresado no es valido." }] })
            }
        }
        if ($("#XID_TIPO_CONTROL_MEDICO_" + ident).val() != "" && listaControl.indexOf($("#XID_TIPO_CONTROL_MEDICO_" + ident).val()) === -1) {
            flg = false;
            objData.push({ ["XID_TIPO_CONTROL_MEDICO_" + ident]: [{ ErrorMessage: "El valor ingresado no es valido." }] })
        }
        if (ident <= 40) {
            if ($("#XID_MEDICO_EXA_ESP_" + ident).val() != "" && listaMedicos.indexOf($("#XID_MEDICO_EXA_ESP_" + ident).val()) === -1) {
                flg = false;
                objData.push({ ["XID_MEDICO_EXA_ESP_" + ident]: [{ ErrorMessage: "El valor ingresado no es valido." }] })
            }
        }
        if (ident >= 41 && ident <= 50) {
            console.log($("#FlgActualizaAdjunto_" + ident).text().trim() == "1" && document.getElementById("DOCUMENTO_ADJUNTO_" + ident).files.length == 0 && $("#docAdjunto_" + ident).text().trim() != "");

            if ($("#FlgActualizaAdjunto_" + ident).text().trim() == "1" && document.getElementById("DOCUMENTO_ADJUNTO_" + ident).files.length == 0 && $("#docAdjunto_" + ident).text().trim() != "") {
                $("#FlgActualizaAdjunto_" + ident).text("0");
                //flg = false;
                //$('#contenedoradjunto_' + ident).addclass("valerror");
                //objdata.push({ ["contenedoradjunto_" + ident]: [{ errormessage: "no se ha adjuntado ningún documento." }] })
            }
            //if (document.getElementById("CERTIFICADO_MATRICULA").files.length == 0) {
            //    flg = false;
            //    $('.input-group.file-caption-main').addClass("valError");
            //    var errorMessage = ($('#FLG_INGLES').val() != "True") ? "Se debe adjuntar el certificado de matrícula." : "The registration certificate must be attached.";
            /*    objData.push({ "CERTIFICADO_MATRICULA": [{ ErrorMessage: errorMessage }] })*/
            //}
        }
    });
    $("#tblDientePaciente td.recorrerDientePaciente").each(function (index, element) {
        var ident = $(this).attr("identificador");

        if ($("#XID_ESTADO_DIENTE_" + ident).val() != "" && listaEstadoDiente.indexOf($("#XID_ESTADO_DIENTE_" + ident).val()) === -1) {
            flg = false;
            objData.push({ ["XID_ESTADO_DIENTE_" + ident]: [{ ErrorMessage: "El valor ingresado no es valido." }] })
        }
    });
    if (flg) {
        $("#divErrorFicha").hide();
    } else {
        divErrFichaExamen(objData);
    }
    return flg;
};

function _GetInfoPersona() {
    var Id_Genero_F = $("#COMBO_GENERO").val();

    if (ValidaInfoPersona()) {
        LimpiarPersona();
        $("#divErrorReniec").hide();
        limpiarError();
        $.ajax({
            dataType: "json",
            url: "/FichaExamen/GetDatosPersona",
            data: {
                XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val(),
                XID_LOCAL_MEDICO: $("#XID_LOCAL_MEDICO").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (data.flg_conexion) {
                    $("#XID_TIPO_DOCUMENTO").data("kendoDropDownList").enable(false);
                    $("#NUMERO_DOCUMENTO").toggleDisable();
                    $('#NOMBRE').val(data.dato.NOMBRE);
                    $('#APELLIDO_PATERNO').val(data.dato.APELLIDO_PATERNO);
                    $('#APELLIDO_MATERNO').val(data.dato.APELLIDO_MATERNO);
                } else {
                    if (!data.rpta) {

                        serviceOutReniec();
                        $("#divErrorReniec").html("");
                        $("#divErrorReniec").html(data.errores);
                        $("#divErrorReniec").show();
                    }
                    else {
                        if (data.errores != '') {
                            $("#divErrorReniec").html("");
                            $("#divErrorReniec").html(data.errores);
                            $("#divErrorReniec").show();
                        }
                        $('#FLG_DISPENSA_MEDICA').val(data.dato.FLG_DISPENSA_MEDICA);
                        $('#XID_PACIENTE').val(data.dato.XID_PACIENTE);
                        $("#XID_TIPO_DOCUMENTO").data("kendoDropDownList").enable(false);
                        $("#NUMERO_DOCUMENTO").toggleDisable();
                        $('#NOMBRE').val(data.dato.NOMBRE);
                        $('#APELLIDO_PATERNO').val(data.dato.APELLIDO_PATERNO);
                        $('#APELLIDO_MATERNO').val(data.dato.APELLIDO_MATERNO);
                        $.trim($("#XID_NACIONALIDAD").data("kendoComboBox").value(data.dato.XID_NACIONALIDAD));
                        $("#FECHA_NACIMIENTO").data("kendoDatePicker").value(data.dato.FECHA_NACIMIENTO);
                        $.trim($("#XID_TIPO_GENERO").data("kendoDropDownList").value(data.dato.XTIPOGENERO));
                        $.trim($("#XID_TIPO_ESTADO_CIVIL").data("kendoDropDownList").value(data.dato.XTIPOESTADOCIVIL));
                        $.trim($("#XID_TIPO_FISICO").data("kendoDropDownList").value(data.dato.XID_DESCRIPCION_FISICA));
                        $.trim($("#XID_COLOR_CABELLO").data("kendoDropDownList").value(data.dato.XID_COLOR_CABELLO));
                        $.trim($("#XID_COLOR_OJO").data("kendoDropDownList").value(data.dato.XID_COLOR_OJOS));
                        $.trim($("#XID_DEPARTAMENTO").data("kendoComboBox").value(data.dato.XDEPARTAMENTO));
                        $.trim($("#XID_PROVINCIA").data("kendoComboBox").value(data.dato.XPROVINCIA));
                        $.trim($("#XID_DISTRITO").data("kendoComboBox").value(data.dato.XDISTRITO));
                        
                        if (data.dato.FLG_NACIDO_EXTRANJERO == "1") {
                            $("input[name='FLG_NACIDO_EXTRANJERO'][value='1']").prop('checked', true);
                            bloquearDesbloquearLugarNacimientoExtranjero();
                        }
                        else {
                            $("input[name='FLG_NACIDO_EXTRANJERO'][value='0']").prop('checked', true);
                            bloquearDesbloquearLugarNacimiento()
                        }

                        $('#LUGAR_NACIMIENTO').val(data.dato.LUGAR_NACIMIENTO);

                        if (data.dato.FLG_TIENE_FICHA_MEDICA && data.dato.FLG_MISMO_LOCAL_MEDICO) {
                            $('#HISTORIA_CLINICA').val(data.dato.O_GENM_FICHA_EXAMEN.HISTORIA_CLINICA);
                            $('#DIRECCION').val(data.dato.O_GENM_FICHA_EXAMEN.DIRECCION);
                            $('#XID_DISTRITO_DOMICILIO').data("kendoComboBox").value(data.dato.O_GENM_FICHA_EXAMEN.XID_DISTRITO_DOMICILIO);
                            $('#TELEFONO').val(data.dato.O_GENM_FICHA_EXAMEN.TELEFONO);
                            $('#CELULAR').val(data.dato.O_GENM_FICHA_EXAMEN.CELULAR);
                            $('#TELEFONO_DOMICILIO').val(data.dato.O_GENM_FICHA_EXAMEN.TELEFONO_DOMICILIO);
                            $('#FAMILIAR_CERCANO').val(data.dato.O_GENM_FICHA_EXAMEN.FAMILIAR_CERCANO);
                            $('#INTOLERANCIA_MEDICAMENTO').val(data.dato.O_GENM_FICHA_EXAMEN.INTOLERANCIA_MEDICAMENTO);

                            if (data.dato.O_GENM_FICHA_EXAMEN.FLG_SUSPENDIDO == "1")
                                $("input[name='FLG_SUSPENDIDO'][value='1']").prop('checked', true);
                            else
                                $("input[name='FLG_SUSPENDIDO'][value='0']").prop('checked', true);

                            $('#MOTIVO_SUSPENDIDO').val(data.dato.O_GENM_FICHA_EXAMEN.MOTIVO_SUSPENDIDO);

                            if (data.dato.O_GENM_FICHA_EXAMEN.FLG_HOSPITALIZADO == "1")
                                $("input[name='FLG_HOSPITALIZADO'][value='1']").prop('checked', true);
                            else
                                $("input[name='FLG_HOSPITALIZADO'][value='0']").prop('checked', true);

                            $('#MOTIVO_HOSPITALIZADO').val(data.dato.O_GENM_FICHA_EXAMEN.MOTIVO_HOSPITALIZADO);
                            $('#OBS_FARMACO').val(data.dato.O_GENM_FICHA_EXAMEN.OBS_FARMACO);

                            var listaParentesco = data.dato.O_GENM_FICHA_EXAMEN.l_T_GEND_FAMILIA_CLINICA;
                            var listaEnfermedad = data.dato.O_GENM_FICHA_EXAMEN.l_T_MAE_ENFERMEDAD;

                            $("#tblFamiliar tr.recorrerfamilia").each(function (index, element) {
                                var parentesco = listaParentesco[index];
                                var ident = $(this).attr("identificador");
                                $("#XID_ESTADO_PACIENTE_" + ident).data("kendoDropDownList").value(parentesco.XID_ESTADO_PACIENTE),
                                    $("#ASMA_ALERGIA_" + ident).data("kendoDropDownList").value(parentesco.XASMA_ALERGIA),
                                    $("#CANCER_" + ident).data("kendoDropDownList").value(parentesco.XCANCER),
                                    $("#DIABETES_" + ident).data("kendoDropDownList").value(parentesco.XDIABETES),
                                    $("#CARDIACA_" + ident).data("kendoDropDownList").value(parentesco.XCARDIACA),
                                    $("#DIGESTIVA_" + ident).data("kendoDropDownList").value(parentesco.XDIGESTIVA),
                                    $("#RENAL_" + ident).data("kendoDropDownList").value(parentesco.XRENAL)
                            });

                            $('select.cmbEnfermedad').each(function (index, element) {
                                var enfermedad = listaEnfermedad[index];
                                var ident = $(element).data("identificador");
                                $("#XID_ADVERBIO_" + ident).data("kendoDropDownList").value(enfermedad.XID_ADVERBIO)
                            });
                        }

                        $.trim($("#XID_TIPO_SANGRE").data("kendoDropDownList").value(data.dato.XID_TIPO_SANGRE));

                        $('#EDAD').val(calcular_edad(data.dato.FECHA_NACIMIENTO));

                        if (data.dato.XTIPOGENERO == Id_Genero_F) {
                            $("#FECHA_REGLA").data("kendoDatePicker").enable(true);
                        } else {
                            $("#FECHA_REGLA").data("kendoDatePicker").value("");
                            $("#FECHA_REGLA").data("kendoDatePicker").enable(false);
                        }       
                    }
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

function _GetInfoDentalPrevio() {
    if (ValidaInfoPersona()) {
        $.ajax({
            dataType: "json",
            url: "/FichaExamen/GetDatosDentalPrevio",
            data: {
                XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val(),
                XID_PERSONA_JURIDICA: $("#XID_PERS_JUR_CENTRO_MED").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $.each(data.Dato, function (ident, element) {
                    var combo = $("#XID_ESTADO_DIENTE_" + (ident + 1)).data("kendoComboBox");
                    var comboValue = element.XID_ESTADO_DIENTE;

                    if (combo.dataSource.data().find(item => item.value === comboValue) === undefined) {
                        comboValue = "";
                    }
                    combo.value(comboValue);
                });
                desbloqObject();
            }
        });
    }
}

function ValidaInfoPersona() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_TIPO_DOCUMENTO").val() == null || $("#XID_TIPO_DOCUMENTO").val() == "") {
        flg = false;
        objData.push({ "XID_TIPO_DOCUMENTO": [{ ErrorMessage: "El campo tipo documento es obligatorio." }] });
    }
    if ($("#NUMERO_DOCUMENTO").val() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "El campo número documento es obligatorio." }] })
    }
    if (!flg) {
        divErrFichaExamen(objData);
    }
    return flg;
}

function LimpiarPersona() {
    $('#XID_PACIENTE').val('');
    $("#NOMBRE").val('');
    $("#APELLIDO_PATERNO").val('');
    $("#APELLIDO_MATERNO").val('');
    $("#XID_NACIONALIDAD").data("kendoComboBox").value(null);
    $("#FECHA_NACIMIENTO").data("kendoDatePicker").value(null);
    $("#EDAD").val('');
    $("#XID_TIPO_GENERO").data("kendoDropDownList").value(null);
    $("#XID_TIPO_ESTADO_CIVIL").data("kendoDropDownList").value(null);
    $("#XID_TIPO_FISICO").data("kendoDropDownList").value(null);
    $("#XID_COLOR_CABELLO").data("kendoDropDownList").value(null);
    $("#XID_COLOR_OJO").data("kendoDropDownList").value(null);
    $("#XID_DEPARTAMENTO").data("kendoComboBox").value(null);
    $("#XID_PROVINCIA").data("kendoComboBox").value(null);
    $("#XID_DISTRITO").data("kendoComboBox").value(null);
    $("#LUGAR_NACIMIENTO").val('');
    $("#XID_TIPO_SANGRE").data("kendoDropDownList").value(null);
    $('#HISTORIA_CLINICA').val('');
    $('#DIRECCION').val('');
    $('#XID_DISTRITO_DOMICILIO').data("kendoComboBox").value(null);
    $('#TELEFONO').val('');
    $('#CELULAR').val('');
    $('#TELEFONO_DOMICILIO').val('');
    $('#FAMILIAR_CERCANO').val('');
    $('#INTOLERANCIA_MEDICAMENTO').val('');
    $("input[name='FLG_NACIDO_EXTRANJERO'][value='0']").prop('checked', true);
    $('#MOTIVO_SUSPENDIDO').val('');
    $("input[name='FLG_HOSPITALIZADO'][value='0']").prop('checked', true);
    $('#MOTIVO_HOSPITALIZADO').val('');
    $('#OBS_FARMACO').val('');

    $("#tblFamiliar tr.recorrerfamilia").each(function (index, element) {
        var ident = $(this).attr("identificador");

        if (ident <= 2) {
            $("#XID_ESTADO_PACIENTE_" + ident).data("kendoDropDownList").text("SANO");
            $("#ASMA_ALERGIA_" + ident).data("kendoDropDownList").text("NO");
            $("#CANCER_" + ident).data("kendoDropDownList").text("NO");
            $("#DIABETES_" + ident).data("kendoDropDownList").text("NO");
            $("#CARDIACA_" + ident).data("kendoDropDownList").text("NO");
            $("#DIGESTIVA_" + ident).data("kendoDropDownList").text("NO");
            $("#RENAL_" + ident).data("kendoDropDownList").text("NO");
        }
        else {
            $("#XID_ESTADO_PACIENTE_" + ident).data("kendoDropDownList").text(null);
            $("#ASMA_ALERGIA_" + ident).data("kendoDropDownList").text("NO");
            $("#CANCER_" + ident).data("kendoDropDownList").text("NO");
            $("#DIABETES_" + ident).data("kendoDropDownList").text("NO");
            $("#CARDIACA_" + ident).data("kendoDropDownList").text("NO");
            $("#DIGESTIVA_" + ident).data("kendoDropDownList").text("NO");
            $("#RENAL_" + ident).data("kendoDropDownList").text("NO");
        }
    });

    $('select.cmbEnfermedad').each(function (index, element) {
        var ident = $(element).data("identificador");
        $("#XID_ADVERBIO_" + ident).data("kendoDropDownList").text("NO");
    });
}

function calcular_edad(fecha) {
    hoy = new Date()
    var array_fecha = fecha.split("/")
    
    if (array_fecha.length != 3)
        return false

    var ano
    ano = parseInt(array_fecha[2]);
    if (isNaN(ano))
        return false

    var mes
    mes = parseInt(array_fecha[1]);
    if (isNaN(mes))
        return false

    var dia
    dia = parseInt(array_fecha[0]);
    if (isNaN(dia))
        return false

    /*si el año de la fecha que recibo solo tiene 2 cifras hay que cambiarlo a 4
    if (ano <= 99)
        ano += 1900*/
    //console.log(hoy.getFullYear());
    //console.log(ano);
    //resto los años de las dos fechas
    edad = (hoy.getFullYear() - ano) - 1; //-1 porque no se si ha cumplido años ya este año
    //console.log(edad);
    //si resto los meses y me da menor que 0 entonces no ha cumplido años. Si da mayor si ha cumplido
    if (hoy.getMonth() + 1 - mes < 0) //+ 1 porque los meses empiezan en 0
        return edad
    if (hoy.getMonth() + 1 - mes > 0)
        return edad + 1

    //entonces es que eran iguales. miro los dias
    //si resto los dias y me da menor que 0 entonces no ha cumplido años. Si da mayor o igual si ha cumplido
    if (hoy.getUTCDate() - dia >= 0)
        return edad + 1

    return edad
}

function calcularIMC() {
    var talla = parseFloat($("#TALLA").val());
    var peso = parseFloat($("#PESO").val());

    if (!isNaN(talla) && !isNaN(peso) && talla !== 0 && peso !== 0) {
        var imc = peso / (talla * talla);
        imc = imc.toFixed(2);
        $("#IMC").val(imc);
    } else {
        $("#IMC").val("0.00");
    }
}

function limpiarError() {
    $("#frmFicha").find(".form-group").removeClass("has-error");
    $("#frmFicha").find(".form-group").find(".help-block").remove();
    $("#frmFicha").find(".mobile").find(".help-block").remove();
    $("#divErrorFicha").hide();
    $("#ulErrorFicha").empty("");
}

function limpiarReniec() {
    LimpiarPersona();
    $("#NUMERO_DOCUMENTO").toggleEnable();
    $("#XID_TIPO_DOCUMENTO").data("kendoDropDownList").enable(true);
    $("#NOMBRE").toggleDisable();
    $("#APELLIDO_PATERNO").toggleDisable();
    $("#APELLIDO_MATERNO").toggleDisable();
    $("#divErrorReniec").html("");
    $("#divErrorReniec").hide();
}

function serviceOutReniec() {
    $("#NOMBRE").val('');
    $("#APELLIDO_PATERNO").val('');
    $("#APELLIDO_MATERNO").val('');
    $("#NUMERO_DOCUMENTO").toggleDisable();
    $("#XID_TIPO_DOCUMENTO").data("kendoDropDownList").enable(false);
    $("#APELLIDO_PATERNO").prop('readonly', false);
    $("#APELLIDO_MATERNO").prop('readonly', false);
    $("#NOMBRE").prop('readonly', false);
}

function deshabilitarElementosRevisadosPorExaminador() {
    $(`#XID_TIPO_DOCUMENTO, #NUMERO_DOCUMENTO, #btnSearchPersona, #btnRefreshPersona, #NOMBRE, #APELLIDO_PATERNO, #APELLIDO_MATERNO, #XID_NACIONALIDAD, #FECHA_NACIMIENTO, #EDAD, #XID_TIPO_GENERO,
        #XID_TIPO_ESTADO_CIVIL, #XID_TIPO_FISICO, #XID_COLOR_CABELLO, #XID_COLOR_OJO, #XID_DEPARTAMENTO, #XID_PROVINCIA, #XID_DISTRITO, #LUGAR_NACIMIENTO,
        input[name=FLG_NACIDO_EXTRANJERO], #HISTORIA_CLINICA, #FECHA_EXAMEN, #XID_TIPO_MOTIVO_EVA_LIC, #XID_TIPO_LICENCIA, #XID_TIPO_CLASE, #FECHA_VENCIMIENTO,
        #DIRECCION, #XID_DISTRITO_DOMICILIO, #TELEFONO, #CELULAR, #TELEFONO_DOMICILIO, #FAMILIAR_CERCANO, #INTOLERANCIA_MEDICAMENTO, #FECHA_REGLA, input[name=FLG_SUSPENDIDO],
        #MOTIVO_SUSPENDIDO, input[name=FLG_HOSPITALIZADO], #MOTIVO_HOSPITALIZADO, #OBS_FARMACO, #TALLA, #PESO, #IMC, #TEMPERATURA, #AD_500, #AI_500, #AD_1000, #AI_1000,
        #AD_2000, #AI_2000, #AD_3000, #AI_3000, #VL_OD, #VL_OI, #VL_CORR_D, #VL_CORR_I, #RE_D, #RE_I, #VC_CX_D, #VC_CX_I, #VC_CORR_D, #VC_CORR_I, #VP_S_CORR, #VP_C_CORR,
        #OBS_GEN_OFTALMOLOGIA, #PA_S_SIS, #PA_S_DIA, #PA_DC_SIS, #PA_DC_DIA, #XID_TIPO_SANGRE`)
        .prop("disabled", true);

    $("#tblFamiliar tr.recorrerfamilia").each(function (index, element) {
        var ident = $(this).attr("identificador");

        $(element).find("#XID_PARENTESCO_" + ident + ", #XID_ESTADO_PACIENTE_" + ident + ", #ASMA_ALERGIA_" + ident + ", #CANCER_" + ident +
            ", #DIABETES_" + ident + ", #CARDIACA_" + ident + ", #DIGESTIVA_" + ident + ", #RENAL_" + ident)
            .prop("disabled", true);
    });

    $('select.cmbEnfermedad').prop("disabled", true);

    $("#tblItemEvaluacion tr.recorrerItemEval").each(function (index, element) {
        var ident = $(this).attr("identificador");

        $(element).find("#XID_ITEM_EVALUACION_CLINICA_" + ident + ", #XID_TIPO_RESULTADO_EXAMEN_" + ident + ", #OBSERVACIONES_" + ident + ", #XID_TIPO_CONTROL_MEDICO_" + ident +
            ", #XID_MEDICO_EXA_ESP_" + ident + ", #DOCUMENTO_ADJUNTO_" + ident)
            .prop("disabled", true);
    });

    $("#tblDientePaciente td.recorrerDientePaciente").each(function (index, element) {
        var ident = $(this).attr("identificador");

        $(element).find("#XID_DIENTE_" + ident + ", #XID_ESTADO_DIENTE_" + ident)
            .prop("disabled", true);
    });
}

function deshabilitarElementosRevisadosPorEvaluador() {
    $(`input[name='FLG_APTO'], #MOTIVO_APTO, #NUMERALES_NO_APTO, #XID_MEDICO_EVALUADOR`).prop("disabled", true);
}

function deshabilitarElementosFichaIncompleta() {
    $(`#XID_TIPO_DOCUMENTO, #NUMERO_DOCUMENTO, #btnSearchPersona, #btnRefreshPersona, #NOMBRE, #APELLIDO_PATERNO, #APELLIDO_MATERNO`).prop("disabled", true);
}

function deshabilitarTodosLosElementos() {
    deshabilitarElementosRevisadosPorExaminador();
    deshabilitarElementosRevisadosPorEvaluador();
    $(`#EXAM_ESPE_ADICIONALES, #OBSERVACIONES_GENERALES, #XID_RESTRICCION_MEDICA`).prop("disabled", true);
}

function habilitarCorrecionDGAC() {
    $(`#EXAM_ESPE_ADICIONALES, #OBSERVACIONES_GENERALES, #OBS_RESTRICCION, input[name='FLG_APTO'], #MOTIVO_APTO, #NUMERALES_NO_APTO, #CorrecionDGAC`).prop("disabled", false);
    $("#XID_RESTRICCION_MEDICA").data("kendoDropDownList").enable(true);
    $("#FLG_CORRIGIENDO").val('True');
}

function esNumero(cadena) {
    return /^\d+$/.test(cadena);
}