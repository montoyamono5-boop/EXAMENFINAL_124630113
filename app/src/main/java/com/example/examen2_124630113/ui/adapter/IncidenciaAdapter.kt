package com.example.examen2_124630113.ui.adapter

import android.content.res.ColorStateList
import android.view.LayoutInflater
import android.view.ViewGroup
import androidx.core.content.ContextCompat
import androidx.recyclerview.widget.DiffUtil
import androidx.recyclerview.widget.ListAdapter
import androidx.recyclerview.widget.RecyclerView
import com.example.examen2_124630113.R
import com.example.examen2_124630113.data.model.Incidencia
import com.example.examen2_124630113.databinding.ItemIncidenciaBinding

class IncidenciaAdapter(
    private val onEditClick: (Incidencia) -> Unit,
    private val onDeleteClick: (Incidencia) -> Unit,
    private val onCambiarEstadoClick: (Incidencia) -> Unit
) : ListAdapter<Incidencia, IncidenciaAdapter.IncidenciaViewHolder>(DiffCallback) {

    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): IncidenciaViewHolder {
        val binding = ItemIncidenciaBinding.inflate(
            LayoutInflater.from(parent.context),
            parent,
            false
        )
        return IncidenciaViewHolder(binding)
    }

    override fun onBindViewHolder(holder: IncidenciaViewHolder, position: Int) {
        holder.bind(getItem(position))
    }

    inner class IncidenciaViewHolder(
        private val binding: ItemIncidenciaBinding
    ) : RecyclerView.ViewHolder(binding.root) {

        fun bind(incidencia: Incidencia) {
            binding.tvTitulo.text = incidencia.titulo
            binding.tvDescripcion.text = incidencia.descripcion
            binding.tvEstado.text = incidencia.estado

            val context = binding.root.context
            val resuelta = incidencia.estado.equals("Resuelta", ignoreCase = true)
            if (resuelta) {
                binding.tvEstado.backgroundTintList = ColorStateList.valueOf(
                    ContextCompat.getColor(context, R.color.status_resolved_bg)
                )
                binding.tvEstado.setTextColor(
                    ContextCompat.getColor(context, R.color.status_resolved)
                )
            } else {
                binding.tvEstado.backgroundTintList = ColorStateList.valueOf(
                    ContextCompat.getColor(context, R.color.status_open_bg)
                )
                binding.tvEstado.setTextColor(
                    ContextCompat.getColor(context, R.color.status_open)
                )
            }

            binding.btnCambiarEstado.text = context.getString(
                if (resuelta) R.string.btn_reabrir else R.string.btn_marcar_resuelta
            )

            binding.root.setOnClickListener { onEditClick(incidencia) }
            binding.btnEditar.setOnClickListener { onEditClick(incidencia) }
            binding.btnEliminar.setOnClickListener { onDeleteClick(incidencia) }
            binding.btnCambiarEstado.setOnClickListener { onCambiarEstadoClick(incidencia) }
        }
    }

    companion object DiffCallback : DiffUtil.ItemCallback<Incidencia>() {
        override fun areItemsTheSame(oldItem: Incidencia, newItem: Incidencia): Boolean {
            return oldItem.id == newItem.id
        }

        override fun areContentsTheSame(oldItem: Incidencia, newItem: Incidencia): Boolean {
            return oldItem == newItem
        }
    }
}
