package com.example.examen2_124630113.ui.activity

import android.os.Bundle
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import androidx.fragment.app.DialogFragment
import com.example.examen2_124630113.R
import com.example.examen2_124630113.data.model.Incidencia
import com.example.examen2_124630113.databinding.DialogIncidenciaBinding

class IncidenciaDialogFragment(
    private val incidenciaToEdit: Incidencia? = null,
    private val onSave: (titulo: String, descripcion: String, estado: String) -> Unit
) : DialogFragment() {

    private var _binding: DialogIncidenciaBinding? = null
    private val binding get() = _binding!!

    override fun onCreateView(
        inflater: LayoutInflater,
        container: ViewGroup?,
        savedInstanceState: Bundle?
    ): View {
        _binding = DialogIncidenciaBinding.inflate(inflater, container, false)
        return binding.root
    }

    override fun onViewCreated(view: View, savedInstanceState: Bundle?) {
        super.onViewCreated(view, savedInstanceState)

        if (incidenciaToEdit != null) {
            binding.tvDialogTitle.text = getString(R.string.title_editar_incidencia)
            binding.etTitulo.setText(incidenciaToEdit.titulo)
            binding.etDescripcion.setText(incidenciaToEdit.descripcion)
            if (incidenciaToEdit.estado.equals("Resuelta", ignoreCase = true)) {
                binding.rbResuelta.isChecked = true
            } else {
                binding.rbAbierta.isChecked = true
            }
        } else {
            binding.tvDialogTitle.text = getString(R.string.title_crear_incidencia)
            binding.rbAbierta.isChecked = true
        }

        binding.btnCancelar.setOnClickListener {
            dismiss()
        }

        binding.btnGuardar.setOnClickListener {
            val titulo = binding.etTitulo.text.toString().trim()
            val descripcion = binding.etDescripcion.text.toString().trim()
            val estado = if (binding.rbResuelta.isChecked) "Resuelta" else "Abierta"

            var hasError = false
            if (titulo.isEmpty()) {
                binding.tilTitulo.error = "El título es obligatorio"
                hasError = true
            } else {
                binding.tilTitulo.error = null
            }

            if (descripcion.isEmpty()) {
                binding.tilDescripcion.error = "La descripción es obligatoria"
                hasError = true
            } else {
                binding.tilDescripcion.error = null
            }

            if (!hasError) {
                onSave(titulo, descripcion, estado)
                dismiss()
            }
        }
    }

    override fun onDestroyView() {
        super.onDestroyView()
        _binding = null
    }

    companion object {
        const val TAG = "IncidenciaDialogFragment"
    }
}
