<script setup>
import { ref, computed, onMounted } from 'vue'
import BookingTable from '../components/BookingTable.vue'
import { bookings } from '../bookingsStore'
import { getBookings, assignBooking, changeBookingStatus, errorMessage } from '../api/bookings'
import { getTrainers } from '../api/users'
import { getHalls } from '../api/halls'
import { statusNames } from '../statuses'
import { currentUser, loadCurrentUser } from '../authStore'

// Одно поле состояния экрана: 'loading' | 'empty' | 'data' | 'error'
const screen = ref('loading')
const errorText = ref('')

// Тренеры для выпадающего списка - только тем, кто назначает
const trainers = ref([])
// Справочник залов для фильтра
const halls = ref([])

// Фильтрация и сортировка на клиенте
const statusFilter = ref('')
const hallFilter = ref('')
const sortKey = ref('createdAt')
const sortDir = ref('desc')

const filteredBookings = computed(() => {
  let list = [...bookings.value]
  if (statusFilter.value) {
    list = list.filter((b) => b.status === statusFilter.value)
  }
  if (hallFilter.value) {
    list = list.filter((b) => b.hallId === Number(hallFilter.value))
  }
  const key = sortKey.value
  list.sort((a, b) => {
    const va = a[key] ?? ''
    const vb = b[key] ?? ''
    const cmp =
      typeof va === 'number' && typeof vb === 'number'
        ? va - vb
        : String(va).localeCompare(String(vb), 'ru')
    return sortDir.value === 'asc' ? cmp : -cmp
  })
  return list
})

function onSort(key) {
  if (sortKey.value === key) {
    sortDir.value = sortDir.value === 'asc' ? 'desc' : 'asc'
  } else {
    sortKey.value = key
    sortDir.value = 'asc'
  }
}

// Результат последнего действия над строкой
const actionMessage = ref('')
const actionError = ref('')
const busyId = ref(null)

async function load() {
  screen.value = 'loading'
  try {
    bookings.value = await getBookings()
    screen.value = bookings.value.length === 0 ? 'empty' : 'data'
  } catch (error) {
    errorText.value = errorMessage(error)
    screen.value = 'error'
  }
}

async function loadTrainers() {
  if (currentUser.value?.role === 'Admin' || currentUser.value?.role === 'Manager') {
    try {
      trainers.value = await getTrainers()
    } catch {
      trainers.value = []
    }
  }
}

async function loadHalls() {
  if (currentUser.value) {
    try {
      halls.value = await getHalls()
    } catch {
      halls.value = []
    }
  }
}

// Заменить строку в общем массиве на ту, что вернул сервер
function replaceRow(updated) {
  const index = bookings.value.findIndex((b) => b.id === updated.id)
  if (index !== -1) {
    bookings.value[index] = updated
  }
}

async function runAction(id, action, okText) {
  if (busyId.value !== null) {
    return
  }
  busyId.value = id
  actionMessage.value = ''
  actionError.value = ''
  try {
    const updated = await action()
    replaceRow(updated)
    actionMessage.value = okText(updated)
  } catch (error) {
    actionError.value = errorMessage(error)
  } finally {
    busyId.value = null
  }
}

function onAssign(id, trainerId) {
  runAction(
    id,
    () => assignBooking(id, trainerId),
    (b) => `Запись ${b.number}: назначен тренер ${b.assigneeFullName}`,
  )
}

function onChangeStatus(id, status) {
  runAction(
    id,
    () => changeBookingStatus(id, status),
    (b) => `Запись ${b.number}: статус изменён`,
  )
}

onMounted(async () => {
  if (!currentUser.value) {
    await loadCurrentUser()
  }
  await Promise.all([load(), loadTrainers(), loadHalls()])
})
</script>

<template>
  <h1>Записи на тренировки</h1>

  <p v-if="actionMessage" class="ok" role="status">{{ actionMessage }}</p>
  <p v-if="actionError" class="error" role="alert">{{ actionError }}</p>

  <p v-if="screen === 'loading'">Загрузка…</p>
  <p v-else-if="screen === 'empty'">Записей пока нет</p>
  <p v-else-if="screen === 'error'" class="error" role="alert">
    {{ errorText }}
    <router-link v-if="errorText === 'Войдите в систему'" to="/login">Перейти ко входу</router-link>
  </p>
  <template v-else>
    <div class="filters">
      <label>
        Статус
        <select v-model="statusFilter">
          <option value="">Все</option>
          <option v-for="(name, code) in statusNames" :key="code" :value="code">{{ name }}</option>
        </select>
      </label>
      <label>
        Зал
        <select v-model="hallFilter">
          <option value="">Все</option>
          <option v-for="hall in halls" :key="hall.id" :value="hall.id">{{ hall.name }}</option>
        </select>
      </label>
    </div>

    <p v-if="filteredBookings.length === 0">По выбранным фильтрам записей нет</p>
    <BookingTable
      v-else
      :items="filteredBookings"
      :trainers="trainers"
      :user="currentUser"
      :busy-id="busyId"
      :sort-key="sortKey"
      :sort-dir="sortDir"
      @assign="onAssign"
      @change-status="onChangeStatus"
      @sort="onSort"
    />
  </template>
</template>

<style scoped>
.filters {
  display: flex;
  flex-wrap: wrap;
  gap: 16px;
  margin-bottom: 16px;
}

.filters label {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 14px;
  color: #51606f;
}

.filters select {
  padding: 6px 10px;
  font: inherit;
  color: #1c2530;
  background: #ffffff;
  border: 1px solid #b6c0cc;
  border-radius: 6px;
}

.error {
  color: #b3261e;
}

.ok {
  color: #1b6e35;
}
</style>
