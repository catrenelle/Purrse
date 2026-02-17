import { ref } from 'vue'

const pageContext = ref('')
const refreshTrigger = ref(0)

export function usePageContext() {
  function setPageContext(context: string) {
    pageContext.value = context
  }

  function clearPageContext() {
    pageContext.value = ''
  }

  function triggerRefresh() {
    refreshTrigger.value++
  }

  return { pageContext, setPageContext, clearPageContext, refreshTrigger, triggerRefresh }
}
