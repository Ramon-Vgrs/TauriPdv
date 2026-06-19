import { defineStore } from 'pinia'

export const useAppStore = defineStore('app', {
  state: () => ({
    workstationName: 'Caixa 01',
    operatorName: 'Operador local',
    salesChannel: 'PDV Desktop',
  }),
  getters: {
    headerSubtitle(state) {
      return `${state.workstationName} - ${state.operatorName}`
    },
  },
})
